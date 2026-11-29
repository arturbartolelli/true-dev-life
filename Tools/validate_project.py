"""Verificação estrutural, sem depender da Unity. Não substitui compilação nem Play Mode."""
from pathlib import Path
import json
import re
import sys

ROOT = Path(__file__).resolve().parents[1]
errors = []


def require(condition, message):
    if not condition:
        errors.append(message)


guids = {}
assets = ROOT / 'Assets'
count = 0
for path in sorted(assets.rglob('*')):
    if path.suffix == '.meta' or path.name.startswith('.'):
        continue
    meta = path.with_name(path.name + '.meta')
    require(meta.is_file(), 'Falta .meta: ' + str(path.relative_to(ROOT)))
    if not meta.exists():
        continue
    match = re.search(r'^guid: ([0-9a-f]{32})$', meta.read_text(errors='replace'), re.M)
    require(match is not None, 'GUID inválido: ' + str(meta.relative_to(ROOT)))
    if match:
        guid = match.group(1)
        require(guid not in guids, 'GUID duplicado: ' + guid)
        guids[guid] = path
    count += 1

for meta in assets.rglob('*.meta'):
    require(meta.with_suffix('').exists(), 'Meta órfão: ' + str(meta.relative_to(ROOT)))

for config in list(assets.rglob('*.asmdef')) + [ROOT / 'Packages/manifest.json', ROOT / 'Packages/packages-lock.json']:
    if config.exists():
        try:
            json.loads(config.read_text())
        except (ValueError, OSError) as error:
            errors.append(str(config.relative_to(ROOT)) + ': ' + str(error))

expected = ['MainMenu', 'Story_Prologo', 'Level1', 'Story_Estagio', 'Level2', 'Story_Junior',
            'Level3', 'Story_Pleno', 'Level4', 'Story_Senior', 'Level5', 'Story_Escolha', 'FinalRun', 'EndingBad', 'EndingGood', 'Credits']
build = (ROOT / 'ProjectSettings/EditorBuildSettings.asset').read_text()
scenes = re.findall(r'path: (Assets/[^\n]+\.unity)\s+guid: ([0-9a-f]+)', build)
require([Path(p).stem for p, _ in scenes] == expected, 'Ordem das cenas diferente da campanha esperada.')
for relative, guid in scenes:
    require((ROOT / relative).exists(), 'Cena ausente: ' + relative)
    require(guids.get(guid) == ROOT / relative, 'GUID da cena não corresponde ao Build Settings: ' + relative)

tracks = ['Truth', 'SpaceAdventure', 'MechanicalComplex', 'TheQuietSpy', 'LastMission',
          'RushPoint', 'Crisis', 'JesterTheme', 'IAmNotClumsy', 'UnknownPlanet']
effects = ['switch_001', 'confirmation_001', 'back_001', 'select_002', 'error_006', 'open_002',
           'bong_001', 'error_004', 'drop_003', 'tick_001', 'click_002', 'confirmation_004']
audio = assets / '_Project/Resources/Audio'
for group, names, suffix in [('Music', tracks, '.mp3'), ('Sfx', effects, '.ogg'), ('Ambience', ['ComputerHum'], '.mp3')]:
    for name in names:
        resource = audio / group / (name + suffix)
        require(resource.exists() and resource.stat().st_size > 500, 'Áudio ausente ou vazio: ' + str(resource.relative_to(ROOT)))
        if resource.exists() and suffix == '.ogg':
            require(resource.read_bytes().startswith(b'OggS'), 'OGG inválido: ' + name)
        meta = resource.with_name(resource.name + '.meta')
        if group in ('Music', 'Ambience') and meta.exists():
            require('loadType: 2' in meta.read_text(), 'Música/ambiente sem streaming: ' + name)

actions = json.loads((assets / 'Settings/InputSystem_Actions.inputactions').read_text())
player = next((m for m in actions['maps'] if m['name'] == 'Player'), {})
require({'Move', 'Jump'} <= {a['name'] for a in player.get('actions', [])}, 'Ações Move/Jump ausentes.')
asm = json.loads((assets / '_Project/Scripts/TrueDevLife.asmdef').read_text())
require({'Unity.InputSystem', 'Unity.TextMeshPro', 'Unity.ugui'} <= set(asm['references']), 'Referências de assembly incompletas.')

if errors:
    print('\n'.join('ERRO: ' + message for message in errors))
    sys.exit(1)
print(f'OK: {count} assets/diretórios com metadados, {len(scenes)} cenas, {len(tracks)} músicas, '
      f'{len(effects)} efeitos e 1 ambiente. JSONs, GUIDs e vínculos estruturais válidos.')
print('Ainda é necessário compilar e executar os testes EditMode/PlayMode na Unity.')

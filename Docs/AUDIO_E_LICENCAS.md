# Áudio integrado e licenças

Foram usados os arquivos anexados à tarefa. As recomendações Lo-bit LAB, Digital Audio e Impact Sounds não vieram como arquivos de áudio no material recebido; esta versão usa o pacote HydroGene e adapta efeitos do Interface Sounds para ocupar esses espaços. Os créditos citam apenas os recursos efetivamente incluídos.

## Música por contexto

| Contexto | Faixa HydroGene | Arquivo em Resources/Audio/Music |
| --- | --- | --- |
| Menu inicial e créditos | 16. Truth | `Truth.mp3` |
| Prólogo e demais interlúdios | 06. Unknown Planet | `UnknownPlanet.mp3` |
| Fase 1 — laboratório | 08. Space Adventure | `SpaceAdventure.mp3` |
| Fase 2 — estágio | 04. Mechanical Complex | `MechanicalComplex.mp3` |
| Fase 3 — júnior | 17. The Quiet Spy | `TheQuietSpy.mp3` |
| Fase 4 — pleno | 05. Last Mission | `LastMission.mp3` |
| Fase 5 — sênior | 15. Rush Point | `RushPoint.mp3` |
| Corrida final | 09. Crisis | `Crisis.mp3` |
| Final ruim | 10. Jester Theme | `JesterTheme.mp3` |
| Final bom | 13. I am not clumsy | `IAmNotClumsy.mp3` |

Todas são chiptune. A seleção substitui, nesta entrega, as referências a lo-fi/synthwave corporativo e moda de viola do GDD por faixas disponíveis no material enviado. A progressão musical e os dois finais têm temas distintos; os estilos exatos descritos no GDD dependem de recursos adicionais.

Autor: **HydroGene**. Licença declarada pelo autor na página oficial: **CC0**, inclusive uso comercial. Fonte: https://hydrogene.itch.io/high-quality-8-bit-musics (consultada em 16/11/2026). O ZIP original fornecido contém 18 faixas; foram incluídas apenas as 10 usadas. Os MP3 foram preservados, com nomes simplificados, e configurados para streaming na Unity.

## Efeitos e ambiente

| Evento | Recurso |
| --- | --- |
| Foco/navegação | `switch_001.ogg` |
| Confirmação | `confirmation_001.ogg` |
| Voltar/pular diálogo | `back_001.ogg` |
| Bloco correto | `select_002.ogg` |
| Bloco errado | `error_006.ogg` |
| Abertura do portal | `open_002.ogg` |
| Inimigo derrotado | `bong_001.ogg` |
| Dano/timeout | `error_004.ogg` |
| Pulo | `drop_003.ogg` |
| Contagem crítica | `tick_001.ogg` |
| Letras do diálogo | `click_002.ogg`, em volume baixo e com limitação da frequência |
| Fase concluída | `confirmation_004.ogg` |
| Laboratório/prólogo | `ComputerHum.mp3`, com volume reduzido na trilha de efeitos |

Os 12 OGG são do **Kenney — Interface Sounds**, CC0. A licença original do pacote foi mantida em `Docs/Licenses/Kenney_Interface_Sounds.txt`. Fonte: https://kenney.nl/assets/interface-sounds.

O MP3 de ambiência é **kai_audio — Computer Hum (440742)**. Fonte oficial: https://pixabay.com/sound-effects/technology-computer-hum-440742/. O item declara Pixabay Content License; deve permanecer integrado ao projeto/jogo. Não é oferecido aqui como download de áudio avulso. Resumo oficial: https://pixabay.com/service/license-summary/.

O ambiente toca somente em Level1 e Story_Prologo. Os efeitos obedecem ao slider de efeitos; a música usa outro slider. Os diálogos herdados que receberem um BeepClip específico no Inspector também respeitam o volume de efeitos.

## Tipografia e arte existente

A fonte do jogo é a **Press Start 2P** (The Press Start 2P Project Authors / CodeMan38, nome reservado "Press Start 2P"), SIL Open Font License 1.1, obtida no repositório do Google Fonts. Fica em `Assets/_Project/Resources/Fonts/PressStart2P.ttf`; a licença está em `Docs/Licenses/PressStart2P_OFL.txt`. A Inter (`Resources/Fonts/Inter-Regular.otf`, OFL 1.1) continua como fonte reserva para caracteres que a Press Start 2P não tem. A escala e a entrelinha da fonte são ajustadas em `ReadableFont.cs`.

Liberation Sans já acompanhava o projeto em `Assets/TextMesh Pro/Fonts`. A licença SIL Open Font License 1.1 recebida foi mantida no mesmo diretório. As molduras, indicadores e fundo geométrico dos menus são construídos em UGUI. Artes, sprites, prefabs e cenários recebidos não foram substituídos; a autoria específica desses recursos não foi inventada nos créditos.

## Trocar uma faixa posteriormente

As músicas estão em `Assets/_Project/Resources/Audio/Music`. O mapeamento fica em `GameAudio.TrackFor`. Para trocar um tema, importe o recurso autorizado, preserve seu `.meta` e atualize o nome de recurso e esta relação de créditos. Não é necessário alterar cada cena ou adicionar AudioSources manualmente.

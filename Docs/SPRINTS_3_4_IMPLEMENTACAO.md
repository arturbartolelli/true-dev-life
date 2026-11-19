# True Dev Life — menus, áudio e acessibilidade

Implementação das entregas de João nas sprints 3 e 4, sobre o projeto enviado em 16/11/2026. Referências: README/GDD do próprio projeto, storyboard `True_Dev_3.pdf`, imagem de referência e documento de seleção de áudio. Unity do projeto: **6000.6.2f1**, com as versões originais de pacotes.

## Como incorporar na sua branch

1. Feche a Unity e preserve o trabalho que já existir na sua branch.
   Confirme com `git branch --show-current` que você está na branch de trabalho `feature/sprint-3-4-ajustes` antes de incorporar os arquivos.
2. Extraia este ZIP em uma pasta separada. O diretório `Projeto` contém o projeto completo, sem caches e sem `.git`.
3. Para aproveitar seu repositório atual, copie **o conteúdo** de `Projeto` para `D:\Programacao\true-dev-life`, aceitando a substituição dos arquivos correspondentes. A pasta `.git` do seu repositório deve continuar no lugar.
4. Abra o repositório pelo Unity Hub usando a Unity 6000.6.2f1 e aguarde a importação dos áudios.
5. Abra `Assets/_Project/Scenes/MainMenu.unity` e pressione Play. Não é preciso arrastar scripts, conectar botões nem preencher clips no Inspector.
6. Execute o roteiro de testes abaixo antes de fazer commit e abrir a PR para `main`.

Os GUIDs dos arquivos existentes foram preservados. As cenas, prefabs, artes, diálogos e códigos de fase recebidos foram mantidos. O áudio e os novos scripts têm seus próprios `.meta`.

## Entregas e comportamento

| Entrega | Comportamento implementado |
| --- | --- |
| Menu inicial | Jogar, Continuar condicionado a save válido, Configurações, Controles, Créditos e Sair; confirma antes de substituir uma campanha existente. |
| Pausa | Acesso por Esc, botão PAUSA no HUD ou tecla remapeada; Continuar, Reiniciar fase, Configurações, Controles e Menu inicial. O relógio e a física ficam parados. |
| Áudio | Volumes independentes para música e efeitos/ambiência, aplicados e salvos imediatamente; prévia dos efeitos ao ajustar o volume. |
| Vídeo | Janela/tela cheia e resolução com botão Aplicar. No Editor, salva a preferência; a troca de exibição acontece na build. |
| Diálogos | Velocidade de 0,25x a 3x com prévia; Enter ou o comando de pulo revelam a fala e depois avançam; configuração de pulo preservada entre sessões. |
| Fase concluída | O portal de Level1–Level5 mostra tempo restante e inimigos realmente derrotados. A cena só avança ao confirmar Continuar. |
| Reinício | Mensagens distintas para dano, tempo esgotado e reinício manual. A fase recarrega automaticamente após 1,3 segundo, mesmo com o jogo pausado. |
| Créditos | Equipe e recursos/licenças; acessíveis pelo menu e pela cena Credits, à qual os dois finais já conduzem. |
| Acessibilidade | Identificadores `[OK]`/`[X]` nas linhas coletadas e `>` no botão em foco, ativados por padrão; remapeamento de teclas; pular o diálogo inteiro por botão ou tecla Tab; opções persistentes. |
| Salvamento | Mantém o sistema de progresso existente. Preferências e controles têm chaves próprias e não são apagados ao começar uma campanha nova. |

Os menus usam molduras chanfradas, fundo geométrico de campus, azul/ciano e foco visível, inspirados na referência. Não foi usada a imagem com vários quadros como fundo do jogo; a interface é desenhada por componentes UGUI e se ajusta ao espaço disponível.

## Controles padrão

| Ação | Teclas |
| --- | --- |
| Mover horizontalmente | A/D ou setas esquerda/direita |
| Pular | Espaço ou W |
| Pausar | Esc; Start no controle |
| Avançar diálogo | Enter ou comando de pulo; botão sul no controle |
| Pular diálogo inteiro | Tab; botão norte no controle; botão PULAR DIÁLOGO |
| Navegar nos menus | Setas/WASD, mouse ou direcional do controle |
| Confirmar menu | Enter/botão sul; clique do mouse |
| Voltar/cancelar | Esc/botão leste |

Na tela Controles, selecione uma das teclas exibidas e pressione a substituta. Esc cancela a captura. O mapeamento é salvo em PlayerPrefs, continua valendo depois de reiniciar o jogo e tem opção de restaurar o padrão. As alternativas de movimento e pulo também podem ser alteradas. Teclas duplicadas são rejeitadas, exceto a combinação intencional de Pular com Avançar diálogo, usada em contextos distintos. Esc fica reservado para cancelar capturas e voltar nos menus; para restaurá-lo como tecla de pausa, use Restaurar padrão. O remapeamento oferecido é de teclado; os atalhos padrão de gamepad foram preservados.

O jogador não recebe comandos de movimento/pulo enquanto navega em menus. Há proteção de entrada no frame de abertura/fechamento para evitar que o Enter/Espaço de confirmação vire um comando no jogo. Os diálogos também param de avançar durante a pausa.

## Roteiro de teste manual

1. **Entrada:** Play em MainMenu. Confirme as seis opções, foco por teclado, clique do mouse e Continuar desativado se não houver save. Jogar deve entrar no prólogo.
2. **Preferências:** altere os dois volumes; ouça a diferença. Em Diálogos, ajuste a velocidade e observe a prévia. Em Acessibilidade, alterne os ícones e a permissão para pular.
3. **Controles:** remapeie pulo para outra tecla; cancele uma tentativa com Esc; tente uma tecla já usada para movimentação e confirme o aviso. Use as novas teclas no jogo. Restaure o padrão.
4. **Persistência:** pare e inicie o Play novamente; confira volumes, velocidade, acessibilidade e teclas. No projeto salvo do repositório, fazer teste em uma build confirma também a persistência fora do Editor.
5. **Diálogos:** avance uma fala ainda digitando e outra já completa; use Tab e o botão Pular; desative a opção e confirme que ambos deixam de pular. Abra pausa durante uma fala e confira que ela não avança por trás do menu.
6. **Pausa:** em Level1, pressione Esc, abra Configurações e Controles, volte e continue. O relógio deve permanecer congelado durante todos esses painéis e continuar do mesmo valor.
7. **Código:** colete um bloco correto e outro incorreto em tentativas separadas. Verifique som, contador, símbolo e cor. Ícones desativados devem retirar os marcadores, sem alterar as regras do puzzle.
8. **Inimigos/portal:** derrote inimigos por pulo e confira o som e +10s; complete o código, ouça a abertura do portal e entre nele. O resumo deve exibir os valores daquela tentativa e esperar Continuar antes do interlúdio.
9. **Dano/timeout:** toque em perigo e deixe o tempo acabar em uma fase comum. Confira as mensagens diferentes e o reinício automático com blocos/relógio reinicializados. Nos últimos 10 segundos, confira o tique acelerado e discreto.
10. **Reinício manual:** pela pausa, clique Reiniciar fase, cancele e depois confirme. Cancelar deve retornar à pausa. Confirmar deve mostrar a tela curta de reinício.
11. **Final e créditos:** no FinalRun, chegar à carteira leva a EndingBad; deixar o tempo acabar leva a EndingGood, sem a tela de timeout das fases comuns. Ambos devem conduzir a Credits depois do diálogo. Verifique nomes, recursos, rolagem e retorno ao menu.
12. **Build:** gere uma versão Windows e teste tela cheia/janela, resoluções, Sair, áudio, remapeamento e Continuar. O comportamento real de exibição não pode ser conferido apenas na Game View.

## Testes automatizados e verificações

- `Assets/_Project/Tests/EditMode/MenuAndAudioTests.cs`: formato do relógio, importação dos clips de cada contexto, efeitos obrigatórios e trilhas distintas para os finais.
- `Assets/_Project/Tests/PlayMode/MenuFlowTests.cs`: pausa durante configurações, conclusão aguardando confirmação, reinício com tempo não escalado e créditos preservando o save.
- `Assets/_Project/Tests/PlayMode/RebindFlowTests.cs`: captura simulada de teclado, gravação do pulo remapeado e rejeição de tecla duplicada.
- Execute em **Window > General > Test Runner**, abas EditMode e PlayMode. Os testes PlayMode carregam as cenas do projeto; salve sua cena de edição antes de iniciá-los.
- `Tools/validate_project.py` confere integridade dos `.meta`, GUIDs, ordem das cenas e recursos de áudio sem exigir a Unity. Execute com Python 3, da pasta do projeto: `python Tools/validate_project.py`.
- No ambiente de preparação, foi possível verificar sintaxe C#, estrutura, referências e arquivos de áudio. **A execução no Unity Editor e o teste jogável não foram realizados aqui.** Os testes fornecidos ainda precisam ser executados no Editor.
- Um harness .NET isolado executou **38 verificações de lógica** com os fontes de LevelFlow, LevelStatistics, GameSettings e regras da campanha. Nesse harness, os serviços da Unity foram simulados; isso verifica a lógica de espera/transição, motivos de reinício e preferências, mas não substitui a compilação com os assemblies reais da Unity.

## Arquivos principais

| Arquivo | Responsabilidade |
| --- | --- |
| `Scripts/Core/GameSettings.cs` | Preferências de áudio, leitura, acessibilidade e vídeo. |
| `Scripts/Core/GameInput.cs` | Comandos de interface e persistência dos remapeamentos do asset de movimento existente. |
| `Scripts/Core/LevelFlow.cs` | Apresentação de resultado/reinício antes de carregar cenas, com proteção contra eventos repetidos. |
| `Scripts/Core/LevelStatistics.cs` | Contagem de inimigos por tentativa. |
| `Scripts/Audio/GameAudio.cs` | Música por contexto, transição de trilhas, efeitos, ambiência e alerta do temporizador. |
| `Scripts/UI/GameMenus*.cs` | Menu inicial, pausa, configurações, controles, créditos, confirmação, resumo e reinício. |
| `Scripts/UI/UiKit.cs`, `PixelPanel.cs`, `MenuFocus.cs` | Construção visual e interação compartilhadas. |
| `Scripts/UI/LevelHud.cs` | HUD integrado aos ícones, relógio, código, bônus e botão de pausa. |
| `Scripts/Narrative/DialogueBox.cs` | Velocidade, som das letras, pulo de diálogo e bloqueio durante menus. |

Os caminhos `Scripts/...` acima são relativos a `Assets/_Project`. Os pontos de integração em PlayerController, PlayerDeath, LevelTimer, LevelCodeManager, Portal, SyntaxBug e EnemyContact disparam os sons e registram os resultados. Nenhum passo de publicação, commit ou merge foi feito por este pacote.

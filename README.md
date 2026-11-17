# True Dev Life

Jogo de plataforma 2D com puzzles de código Python, desenvolvido na Unity.

Implementação de menus, áudio e acessibilidade das sprints 3 e 4: veja [como abrir, incorporar na branch e testar](Docs/SPRINTS_3_4_IMPLEMENTACAO.md). A seleção integrada e as atribuições estão em [Áudio e licenças](Docs/AUDIO_E_LICENCAS.md).

> Conteúdo extraído do [GDD True Dev Life](https://docs.google.com/document/d/1GYnrbZNTwGzqbQKNyCV5lkvePDzJQ_p-qtW1G5HDJlE/edit) (Google Docs).

## Integrantes

| Nome | Matrícula |
|---|---|
| Artur Lima Santos Bartolelli Resende | 2315040 |
| Gustavo Furtado de Holanda Bastos | 2320400 |
| Vitor Vargas Cardoso | 2315762 |
| João Vítor Maia | 2519755 |

## Sumário

1. [Visão Geral](#1-visão-geral)
2. [Mecânicas de Jogo](#2-mecânicas-de-jogo)
3. [Mundo e Narrativa](#3-mundo-e-narrativa)
4. [Níveis e Ambientes](#4-níveis-e-ambientes)
5. [Arte e Áudio](#5-arte-e-áudio)
6. [Interface do Usuário (UI)](#6-interface-do-usuário-ui)
7. [Considerações Técnicas](#7-considerações-técnicas)
8. [Cronograma](#8-cronograma)

---

## 1. Visão Geral

**Gênero:** Plataforma 2D, puzzle e aventura, com elementos de humor e progressão.

**Plataforma(s):** PC, inicialmente desenvolvido para Windows, com possibilidade de compatibilidade com macOS.

**Público-alvo:** Adolescentes e jovens adultos, especialmente estudantes e pessoas familiarizadas com programação, tecnologia e cultura universitária. Faixa etária sugerida: 12+.

### Resumo do Conceito

*True Dev Life* acompanha a trajetória de um estudante de Ciência da Computação que inicia sua jornada como desenvolvedor dentro de um laboratório da UNIFOR. Em fases de plataforma 2D, o jogador precisa explorar o ambiente e coletar, na ordem correta, blocos de código Python espalhados pelo cenário. Ao completar o código, o portal da fase se abre e permite o avanço para a próxima fase.

O jogo é estruturado inicialmente em **cinco níveis**, representando a evolução profissional do protagonista. Conforme progride, os códigos tornam-se mais complexos, novos obstáculos e inimigos são introduzidos e tanto o personagem quanto os cenários evoluem visualmente, acompanhando simbolicamente o aumento de sua senioridade como desenvolvedor.

Além da proposta educacional, o jogo utiliza humor relacionado à vida acadêmica e ao mercado de tecnologia. Ao final da jornada, uma corrida de poucos segundos até uma carteira de trabalho decide, em tom de comédia, entre dois finais. Se chegar a tempo, o protagonista recebe o bad ending: aceita uma proposta de contratação **PJ no valor de R$ 2.000**, acompanhada de cláusulas e "benefícios" questionáveis. Se não chegar, recebe o good ending e alcança seu verdadeiro triunfo: abandonar a carreira de desenvolvimento, tornar-se fazendeiro e viver feliz em sua fazenda.

### Visão Artística

O jogo utilizará inicialmente uma estética simples e propositalmente limitada, representando o começo da carreira do protagonista. Conforme o jogador progride, os cenários, efeitos visuais, inimigos e o próprio personagem recebem maior nível de detalhamento.

A ambientação começa em laboratórios universitários inspirados na UNIFOR e gradualmente pode assumir características mais exageradas e surreais, representando as dificuldades crescentes da vida de um desenvolvedor. O tom mistura **humor, referências à programação e momentos de tensão**, sem abandonar uma estética leve e estilizada.

---

## 2. Mecânicas de Jogo

### Jogabilidade Central

O jogador controla o desenvolvedor em fases de plataforma 2D, saltando entre plataformas e explorando cada ambiente em busca de blocos de código espalhados pelo mapa. Durante a exploração, deverá desviar de obstáculos, evitar ou derrotar inimigos e descobrir em que ordem os fragmentos devem ser coletados para completar o código da fase.

A ordem de coleta é o próprio puzzle: cada bloco coletado ocupa a próxima linha do código da fase. O jogo apenas compara a sequência coletada com a solução esperada, sem precisar executar o código de fato. Quando todos os blocos são coletados na ordem correta, o portal da fase se abre e o jogador pode seguir para a próxima fase. Se um bloco for pego na ordem errada, o código fica incorreto e o portal permanece fechado; nesse caso, o jogador deve reiniciar a fase pelo menu de pausa.

Por exemplo, uma fase inicial poderia exigir apenas:

```python
x = 5
y = 10
print(x + y)
```

Os blocos `x = 5`, `y = 10` e `print(x + y)` poderiam estar separados pelo cenário. Em níveis posteriores, seriam introduzidas estruturas mais complexas, como condicionais, laços, funções e estruturas de dados.

Cada fase tem um tempo limite, exibido no temporizador. Se o tempo acabar, a fase é reiniciada. Não há barra de vida: assim como em Super Mario, qualquer dano — de um inimigo ou de um obstáculo — faz a fase recomeçar do início, com o relógio reiniciado. Em compensação, o jogador pode derrotar inimigos pulando sobre a cabeça deles, e cada inimigo derrotado concede 10 segundos extras no temporizador.

### Objetivos e Progressão

O objetivo principal de cada nível é encontrar os fragmentos necessários e coletá-los na ordem correta para completar o código que abre o portal da fase, antes que o tempo acabe.

A dificuldade aumenta progressivamente ao longo dos cinco níveis. As primeiras fases utilizam poucos blocos e conceitos simples de Python. Posteriormente, são adicionados fragmentos incorretos, maior quantidade de possibilidades, mapas mais complexos, inimigos e problemas de programação mais elaborados.

Essa progressão também representa a evolução profissional do protagonista, que pode passar simbolicamente por estágios como **estudante → estagiário → desenvolvedor júnior → desenvolvedor pleno → desenvolvedor sênior**.

### Sistema de Recompensas

Completar os códigos abre o portal da fase e permite avançar na narrativa. Derrotar um inimigo pulando sobre a cabeça dele concede 10 segundos extras no temporizador. O jogador também poderá ser recompensado por exploração, resolução eficiente dos desafios e descoberta de elementos escondidos.

Itens ou informações secretas espalhados pelos níveis funcionam como easter eggs que antecipam, de forma bem-humorada, o **final da fazenda**, incentivando o jogador a explorar além do caminho obrigatório.

### Aplicação de conceitos de Computação

O conteúdo de Computação do jogo está concentrado exclusivamente nos puzzles de código. Para avançar, o jogador precisa ler, interpretar e coletar na ordem correta trechos de Python, aplicando conceitos como variáveis, operadores, condicionais, laços, funções e estruturas de dados. Dessa forma, a programação não aparece apenas como tema visual: ela é a própria mecânica central de progressão do jogo.

---

## 3. Mundo e Narrativa

### Cenário

A história começa em um laboratório de informática inspirado nos laboratórios da **Universidade de Fortaleza (UNIFOR)**. Inicialmente, o ambiente parece relativamente comum: computadores, mesas, corredores e salas de aula.

Conforme o protagonista progride, porém, o espaço começa a representar de maneira cada vez mais exagerada sua entrada no mundo profissional. Os laboratórios podem se transformar em ambientes maiores e mais complexos, misturando elementos acadêmicos com referências ao cotidiano de desenvolvimento de software.

Cada fase representa simultaneamente um novo desafio técnico e uma nova etapa da carreira do personagem.

### História e Personagens

O protagonista é um estudante de Ciência da Computação aprendendo Python que, por circunstâncias inicialmente desconhecidas, precisa completar códigos espalhados pelos ambientes para conseguir avançar.

A cada nível, seu conhecimento e sua senioridade aumentam. Entretanto, essa evolução também apresenta novos problemas: códigos maiores, sistemas mais difíceis, inimigos mais perigosos e situações progressivamente absurdas relacionadas à carreira de tecnologia.

Outros personagens poderão aparecer ao longo da jornada, como professores, colegas, recrutadores ou figuras caricatas do mercado de desenvolvimento, servindo tanto como elementos narrativos quanto como fontes de desafios e humor.

Entre as fases, pequenas telas narrativas apresentam diálogos curtos entre o protagonista e esses personagens. Essas cenas fazem a transição entre os níveis, contextualizam a nova etapa da carreira — como a primeira entrevista de estágio ou a promoção para júnior — e reforçam o humor do jogo, sem interromper por muito tempo o ritmo da jogabilidade.

### Fase Final e Finais

Na fase final, depois de receber a tão sonhada proposta de emprego, o protagonista enfrenta o desafio final: uma carteira de trabalho aparece no fim de um corredor em linha reta, e o jogador tem apenas alguns segundos para alcançá-la. Não há inimigos, obstáculos ou fragmentos de código — apenas uma corrida contra o relógio. Diferentemente das outras fases, aqui o fim do tempo não reinicia a fase. A ironia é proposital: depois de cinco níveis de desafios, o futuro do protagonista se resume a chegar ou não à carteira de trabalho a tempo. O resultado define um dos dois finais, ambos em tom de comédia, e inverte a lógica tradicional dos jogos — "falhar" no último desafio é justamente o que garante o final feliz:

| Final | Condição | Resultado |
|---|---|---|
| **Bad Ending — "O Dev"** | Alcançar a carteira de trabalho a tempo | O protagonista é levado oficialmente para a vida de programador profissional: contrato PJ, salário de R$ 2.000 e uma série de cláusulas e "benefícios" bastante questionáveis. Ele aceita a proposta e inicia sua carreira — o que o jogo, com toda a ironia, considera o final ruim. |
| **Good Ending — "A Fazenda"** | O tempo acabar antes de chegar à carteira | O protagonista simplesmente desiste, abandona tudo, compra uma fazenda e passa o restante de seus dias cuidando de plantações e animais, esquecendo de vez a vida de programação. Finalmente livre de bugs, deploys e processos seletivos. |

### Elementos de Lore

O mundo utilizará referências à vida universitária, programação e cultura de desenvolvimento como parte de sua identidade. Mensagens escondidas em computadores, códigos quebrados, commits, erros de compilação, placas, objetos e diálogos poderão contar pequenas histórias sobre estudantes e desenvolvedores que passaram anteriormente pelos mesmos ambientes.

Alguns desses elementos também funcionarão como prenúncios do good ending. Ao longo das fases, pequenas referências aparentemente sem importância — sementes, plantas, mensagens sobre abandonar a tecnologia ou objetos relacionados à agricultura — poderão indicar que existe uma segunda saída para a trajetória do protagonista.

Assim, a história aparente do jogo é sobre **tornar-se um desenvolvedor melhor**.

---

## 4. Níveis e Ambientes

### Estrutura dos Níveis

O jogo é estruturado em cinco níveis lineares que acompanham a evolução profissional do protagonista (de estudante a sênior). Cada nível funciona como um mapa de plataforma 2D dividido em seções, onde o jogador precisa saltar entre plataformas, evitar perigos e coletar fragmentos de código Python espalhados estrategicamente pelo cenário na ordem correta, abrindo o portal que leva à próxima fase. Depois do quinto nível, há uma fase final especial: um corredor curto em linha reta, sem inimigos nem blocos de código, que funciona como a corrida que decide o final do jogo.

### Design dos Ambientes

Os cenários utilizam uma direção artística 2D estilizada. O primeiro nível se passa em laboratórios de informática tradicionais da **Universidade de Fortaleza (UNIFOR)**, com mesas, computadores antigos e paredes decoradas com diagramas de fluxo. Conforme o jogador avança, os ambientes evoluem gradualmente para escritórios corporativos modernos. As plataformas de salto são formadas por elementos temáticos da rotina acadêmica e tecnológica, como pilhas de livros de computação, bancadas de trabalho e cabos de rede suspensos.

### Desafios e Obstáculos

**Inimigos (Bugs e Falhas de Software):** Criaturas baseadas em erros de programação que patrulham ou defendem as plataformas. Encostar em um inimigo faz a fase recomeçar, mas o jogador pode derrotá-los pulando sobre a cabeça deles e ganhar 10 segundos extras no temporizador.

| Inimigo | Comportamento |
|---|---|
| *Bug de Sintaxe* | Caminha de um lado para o outro bloqueando o caminho |
| *Loop Infinito* | Inimigo voador que executa um padrão repetitivo de ataque |
| *Null Pointer* | Uma sombra ágil que surge repentinamente |

**Obstáculos de Ambiente:** Vãos e buracos no chão simulando falhas estruturais nos laboratórios, cabos de alta tensão desencapados que causam dano por eletricidade e pisos escorregadios por derramamento de café. Cair em um vão ou tocar em um cabo faz a fase recomeçar.

---

## 5. Arte e Áudio

### Estilo Visual

O jogo adota uma estética pixel art 2D limpa e nostálgica, combinando elementos da cultura geek com a identidade visual da **Universidade de Fortaleza (UNIFOR)**. A paleta de cores principal baseia-se nos tons oficiais da instituição:

- **Azul institucional:** cor predominante, para transmitir confiança e tecnologia.
- **Cinza e branco:** ambientes acadêmicos e corporativos limpos.
- **Verde vibrante:** destaque para elementos de código compilado com sucesso.
- **Tons avermelhados:** alerta sobre bugs e perigos.

### Design de Personagens

O protagonista é representado como um estudante universitário típico da área de tecnologia: veste roupas casuais (como moletom e mochila nas costas), podendo carregar um notebook sob o braço. Sua silhueta e animações são fluidas, garantindo precisão nos saltos e interações do gênero plataforma 2D.

### Trilha Sonora e Efeitos Sonoros

A trilha sonora acompanha a evolução da carreira: começa com melodias *chiptune* leves e inspiradas em clássicos dos fliperamas misturadas com sons ambientes de laboratório universitário, evoluindo gradualmente para batidas de *lo-fi synthwave* mais imersivas nos escritórios corporativos.

Os efeitos sonoros utilizam bips de teclado mecânico, sons clássicos de erros de sistema e alertas de compilação bem-sucedida para reforçar o feedback imediato das ações do jogador. As principais ações do jogo terão sons próprios e simples:

- Som curto ao coletar um bloco na ordem correta.
- Som de erro quando um bloco é pego fora de ordem.
- Som de abertura do portal.
- Som ao derrotar um inimigo, acompanhando o aviso "+10s".
- Som de falha quando o jogador sofre dano e a fase reinicia.
- Tique-taque que acelera nos últimos 10 segundos do temporizador.
- Nos diálogos, as letras aparecem acompanhadas de bipes curtos, como nos jogos feitos no RPG Maker.

Os dois finais também terão músicas próprias para reforçar a comédia: uma música corporativa genérica no Bad Ending e uma moda de viola tranquila no Good Ending da fazenda.

As músicas e os efeitos sonoros serão obtidos em bancos gratuitos, e seus autores serão citados na tela de créditos.

---

## 6. Interface do Usuário (UI)

### Layout e Design

A interface durante as fases é minimalista, para deixar o cenário em evidência.

- **Painel de código (canto superior esquerdo):** mostra uma linha cinza vazia para cada bloco do código Python da fase, sem revelar a resposta. À medida que o jogador coleta os fragmentos, cada bloco preenche a próxima linha e ganha cor, indicando visualmente o progresso e permitindo perceber quando algum bloco foi pego na ordem errada.
- **Temporizador (topo central):** contagem regressiva que cria tensão ao lembrar constantemente o jogador de que o tempo está correndo. Ao derrotar um inimigo, um aviso "+10s" aparece brevemente junto ao relógio.

### Funcionalidade

O painel de código e o temporizador são atualizados automaticamente durante a jogabilidade, sem que o jogador precise abrir menus para acompanhar seu progresso. Nas telas narrativas entre as fases, os diálogos seguem o formato clássico dos jogos feitos no RPG Maker: uma caixa de texto na parte inferior da tela, com o nome e o retrato do personagem que está falando, e o jogador avança as falas pressionando uma tecla.

### Menus e Telas

| Tela | Conteúdo |
|---|---|
| **Menu inicial** | Jogar, Continuar, Configurações, Controles, Créditos e Sair |
| **Menu de pausa** (tecla Esc) | Continuar, Reiniciar fase (usado principalmente quando um bloco é coletado na ordem errada), Configurações, Controles e Voltar ao menu inicial |
| **Configurações** | Volume da música e dos efeitos sonoros, modo tela cheia ou janela, resolução e velocidade do texto dos diálogos |
| **Fase concluída** | Exibida ao entrar no portal; mostra o tempo restante e os inimigos derrotados antes da tela narrativa seguinte |
| **Tela de reinício** | Quando o jogador sofre dano ou o tempo acaba, uma mensagem curta e bem-humorada no estilo de erro de compilação aparece e a fase recomeça rapidamente |
| **Créditos** | Exibidos após qualquer um dos finais, com os nomes dos integrantes da equipe e a atribuição das músicas, efeitos sonoros e outros recursos gratuitos de terceiros utilizados no jogo, conforme exigido por suas licenças |

### Controles

| Ação | Teclas |
|---|---|
| Mover | Setas ou A/D |
| Pular | Espaço ou W |
| Pausar | Esc |
| Avançar diálogos | Enter ou Espaço |

Todas as teclas podem ser alteradas na tela de controles.

### Acessibilidade

- O progresso do código não depende apenas da cor: cada linha preenchida também exibe um ícone de confirmação, e o painel mostra um contador (por exemplo, "2/3"), ajudando jogadores com daltonismo.
- Os blocos de código usam fonte grande e de alto contraste.
- As teclas podem ser remapeadas na tela de controles.
- Os diálogos podem ser acelerados ou pulados.

---

## 7. Considerações Técnicas

**Motor de Jogo:** O desenvolvimento de *True Dev Life* será realizado na **Unity**, escolhida por seu excelente suporte nativo ao desenvolvimento 2D (incluindo ferramentas como o Tilemap e o sistema de física 2D) e facilidade de integração com scripts em C#.

**Otimização:** Para garantir um desempenho fluido e estável em diferentes configurações de hardware, serão adotadas estratégias como:

- Uso de *atlases* de sprites para reduzir chamadas de desenho (*draw calls*).
- Gerenciamento eficiente de memória para carregamento de cenas.
- Otimização de colisões e scripts que controlam o comportamento dos inimigos e fragmentos de código.

---

## 8. Cronograma

### Fases de Desenvolvimento

O projeto será desenvolvido em sprints semanais, agrupadas em quatro fases:

1. **Pré-produção:** finalização do GDD, definição dos códigos Python de cada nível e primeiros esboços de arte.
2. **Protótipo:** uma fase de teste com movimentação, pulo, coleta de blocos na ordem correta, temporizador e abertura do portal funcionando.
3. **Produção:** construção dos cinco níveis e da fase final da carteira de trabalho, inimigos, obstáculos, arte, áudio, telas narrativas e menus.
4. **Polimento e testes:** correção de bugs, balanceamento do tempo de cada fase, testes com jogadores e preparação da versão final.

Ao fim de cada fase, a equipe deve ter uma versão jogável ou um material concluído para revisão.

### Metodologia

Scrum, com sprints de uma semana. As tarefas do jogo ficam organizadas em um backlog. No início de cada semana, a equipe se reúne para o planejamento da sprint e define as entregas de cada integrante para aquela semana. Ao final da semana, a equipe revisa o que foi entregue, discute o que pode melhorar, ajusta as prioridades e redistribui as tarefas pendentes para a sprint seguinte. O andamento das tarefas pode ser acompanhado em um quadro Kanban, com as colunas **A fazer**, **Em andamento** e **Concluído**.

### Equipe

Artur Lima Santos Bartolelli Resende, Gustavo Furtado de Holanda Bastos, Vitor Vargas Cardoso e João Vítor Maia.

A equipe não terá papéis fixos: as responsabilidades serão distribuídas semanalmente, no planejamento de cada sprint, e cada integrante ficará responsável pelas entregas atribuídas a ele naquela semana, como programação de mecânicas, criação de arte, montagem de níveis, áudio, interface ou testes.

### Planejamento das Sprints

O desenvolvimento começa na **segunda-feira, 19/10/2026**, e a entrega final está prevista para **quinta-feira, 19/11/2026**. O período foi dividido em quatro sprints semanais e uma semana curta de fechamento. As tarefas abaixo são as entregas previstas para cada integrante em cada semana; elas podem ser redistribuídas na reunião de planejamento, conforme o andamento do projeto.

| Sprint | Período | Fase | Meta |
|---|---|---|---|
| Sprint 1 | 19/10 a 25/10 | Pré-produção | GDD finalizado, conteúdo das fases definido e base do projeto criada |
| Sprint 2 | 26/10 a 01/11 | Protótipo | Nível 1 jogável do início ao fim |
| Sprint 3 | 02/11 a 08/11 | Produção I | Níveis 1 a 3 jogáveis, com diálogos e áudio |
| Sprint 4 | 09/11 a 15/11 | Produção II | Jogo completo, do menu inicial aos créditos |
| Semana de entrega | 16/11 a 19/11 | Polimento e testes | Versão final entregue em 19/11 |

#### Sprint 1 — 19/10 a 25/10 (Pré-produção)

**Meta:** GDD finalizado, conteúdo das fases definido e base do projeto criada.

- **Artur:** criar o projeto na Unity, o repositório Git e a estrutura de cenas; programar a movimentação e o pulo do personagem.
- **Gustavo:** definir os códigos Python de cada um dos cinco níveis, incluindo os blocos corretos, os blocos incorretos e a ordem de coleta; escrever o roteiro das telas narrativas e dos dois finais.
- **Vitor:** definir a paleta de cores; criar os sprites do protagonista (parado, andando e pulando) e o tileset do laboratório da UNIFOR.
- **João:** montar o backlog e o quadro Kanban; selecionar músicas e efeitos sonoros gratuitos, anotando o autor e a licença de cada um para os créditos; esboçar o HUD e as telas de menu.

#### Sprint 2 — 26/10 a 01/11 (Protótipo)

**Meta:** nível 1 jogável do início ao fim.

- **Artur:** programar a coleta de blocos com verificação da ordem, a abertura do portal e o reinício da fase ao sofrer dano.
- **Gustavo:** programar o temporizador, o reinício da fase quando o tempo acaba e o primeiro inimigo (Bug de Sintaxe), com patrulha e derrota por pulo na cabeça concedendo +10 segundos.
- **Vitor:** criar os sprites dos blocos de código, do portal e do Bug de Sintaxe; montar o nível 1 no Tilemap.
- **João:** implementar o HUD (painel com linhas cinza, contador de blocos, temporizador e aviso "+10s") e o menu de pausa com a opção Reiniciar fase.

#### Sprint 3 — 02/11 a 08/11 (Produção I)

**Meta:** níveis 1 a 3 jogáveis, com diálogos e áudio.

- **Artur:** programar os inimigos Loop Infinito e Null Pointer e os obstáculos de ambiente (vãos, cabos elétricos e piso escorregadio).
- **Gustavo:** programar o sistema de diálogos no estilo RPG Maker e as telas narrativas entre as fases; inserir os códigos dos níveis 2 e 3.
- **Vitor:** criar a arte e montar os níveis 2 e 3; desenhar os retratos dos personagens usados nos diálogos.
- **João:** implementar o menu inicial e as telas de configurações e controles; integrar a música e os efeitos sonoros ao jogo.

#### Sprint 4 — 09/11 a 15/11 (Produção II)

**Meta:** jogo completo, do menu inicial aos créditos.

- **Artur:** programar a fase final da carteira de trabalho, a lógica dos dois finais e o salvamento de progresso (opção Continuar).
- **Gustavo:** inserir os códigos dos níveis 4 e 5 e os easter eggs relacionados ao final da fazenda.
- **Vitor:** criar a arte e montar os níveis 4 e 5, o corredor final com a carteira de trabalho e as cenas dos dois finais.
- **João:** implementar a tela de fase concluída, a tela de reinício, os créditos e as opções de acessibilidade (ícone de confirmação, remapeamento de teclas e opção de pular diálogos).

#### Semana de entrega — 16/11 a 19/11 (Polimento e testes)

**Meta:** versão final entregue em 19/11.

- **Todos:** jogar o jogo completo e registrar os bugs encontrados no quadro Kanban.
- **Artur e Gustavo:** corrigir os bugs, ajustar o tempo limite de cada fase e gerar a versão final para Windows.
- **Vitor e João:** fazer os ajustes finais de arte e áudio, revisar o GDD e preparar a apresentação do projeto.

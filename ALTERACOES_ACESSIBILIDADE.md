# True Dev Life — acessibilidade

## Estado atual
- Opção **Cliques do mouse**, preferência correspondente e atalho **F8** removidos.
- Navegação dos menus por setas/WASD, confirmação com Enter e retorno com Esc. Sliders ajustados com esquerda/direita.
- EventSystem padrão do Input System preservado para navegação da UI, sem controle personalizado de ativação/desativação do mouse.
- Cursor e indicador de foco permanecem visíveis.
- Paleta azul/laranja aplicada ao cenário, personagens e objetos por pós-processamento URP, além dos painéis, bordas e resultados da interface.
- Alto contraste nos painéis e textos. [OK] e [X] permanecem independentemente das cores.
- Tique-taque final em **Configurações > Acessibilidade > Mais opções**. Desligar o som mantém o relógio visível.
- Texto instantâneo e bipes em **Configurações > Diálogos**.
- Preferências salvas em PlayerPrefs. A preferência antiga de mouse não é mais lida.

## Conferência na Unity
1. Abra o projeto na Unity 6000.6.2f1 e aguarde a compilação.
2. Navegue com setas e Enter até Configurações > Acessibilidade. Não deve existir opção de mouse.
3. Teste paleta e alto contraste. Durante uma fase, pause, altere a paleta e compare o cenário ao continuar.
4. Em Mais opções, teste o tique-taque com dez segundos restantes na fase.
5. Em Áudio, ajuste os volumes usando esquerda/direita.
6. Confira texto instantâneo e bipes em Diálogos; teste pausa, retorno e conclusão da fase pelo teclado.
7. Feche e abra o jogo para conferir persistência das opções restantes.

## Validação
Validação estrutural de assets, GUIDs, cenas, JSONs e recursos de áudio, e análise de sintaxe C# executadas fora da Unity. Testes PlayMode do filtro e tique-taque foram mantidos; testes da opção de mouse foram retirados. Compilação e execução na Unity ainda precisam ser verificadas no Editor.

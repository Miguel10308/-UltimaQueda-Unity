# Última Queda Unity - Etapa 2: cena inicial de login

Este pacote acrescenta uma primeira cena de login à estrutura inicial. Ele ainda é um protótipo técnico, não um jogo completo e não é um APK.

## O que foi acrescentado
- `Assets/Scenes/Login.unity`: cena inicial configurada no Build Settings.
- `Assets/Scripts/Bootstrap/LoginSceneBootstrap.cs`: monta a interface de login em runtime, sem precisar importar imagens ou fontes externas.
- `LoginController.Configure(...)`: permite conectar os campos e o texto de status criados pela cena.
- Dependência `com.unity.ugui` para os componentes de interface usados.

## Como abrir
1. Extraia a pasta do projeto.
2. Abra-a no Unity Hub com Unity 6 (6000.0.38f1 ou versão compatível).
3. Abra `Assets/Scenes/Login.unity`.
4. Execute com Play. A tela é montada automaticamente.

## Como testar a integração com segurança
- Use somente uma conta de teste já existente.
- Não use sua conta principal nem dados importantes no primeiro teste.
- A tela tenta chamar as rotas configuradas em `ApiClient.cs`.
- As rotas e o formato real das respostas ainda precisam ser confirmados contra o backend atual antes de considerar a integração aprovada.
- Não foi feita nenhuma alteração no Render, no banco de dados ou no jogo HTML.

## Limitações desta entrega
- Não foi possível executar o Unity Editor nem compilar/testar esta cena neste ambiente.
- Este pacote não contém APK e não prova que o servidor atualmente aceite essas rotas.
- O Unity Editor não roda oficialmente no Android; abrir a cena e compilar o APK exige um ambiente Unity compatível.
- A interface usa o sistema UI clássico (`InputField`/`Text`) para manter a implementação simples nesta etapa.

## Próxima etapa
Validar a cena no Unity, confirmar as rotas do backend e testar login com uma conta de teste. Só depois disso devemos avançar para a cena de treinamento 3D.

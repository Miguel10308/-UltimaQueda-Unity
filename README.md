# Última Queda Unity - Etapa 1 (estrutura inicial)

Este pacote é um **esqueleto de migração**, não um jogo completo nem um APK compilado.

## Objetivo
Preparar a base Unity para Android sem alterar o jogo HTML, o servidor Render ou o banco de dados atual.

## Compatibilidade
- Unity 6 (6000.0) ou versão LTS compatível.
- Plataforma alvo: Android.
- Projeto leve, sem pacotes gráficos pesados nesta primeira etapa.

## Como abrir
1. Extraia a pasta `UltimaQueda_Unity_Inicial`.
2. Abra Unity Hub em um computador com Unity instalado.
3. Selecione **Add / Adicionar projeto** e escolha essa pasta.
4. Abra `File > Build Profiles` e selecione Android quando chegar à etapa de build.

**Limitação importante:** o Unity Editor não roda oficialmente no Android. Este pacote pode ser guardado e enviado ao GitHub pelo celular, mas a abertura da cena e a compilação do APK ainda exigem um ambiente Unity compatível. Não há APK neste pacote.

## Backend preservado
O cliente usa as rotas existentes do serviço:
- `POST /api/auth/login`
- `GET /api/auth/me`
- `PUT /api/game/save`

Base URL atual: `https://ultima-queda.onrender.com`

O código não cria tabelas, não altera contas, não redefine senhas e não executa migrações no banco. O token JWT é mantido apenas em memória nesta primeira etapa. A persistência segura do token e a conversão integral de `gameData` serão tratadas depois de validar o contrato com o servidor.

## Estrutura
- `Assets/Scripts/Networking/ApiClient.cs`: chamadas HTTP de login, sessão e salvamento.
- `Assets/Scripts/Networking/ApiDtos.cs`: modelos de resposta.
- `Assets/Scripts/Player/ThirdPersonMotor.cs`: movimentação 3D básica de protótipo.
- `Assets/Scripts/UI/LoginController.cs`: exemplo de integração de login com UI.
- `Docs/MIGRATION_PLAN.md`: etapas e critérios de preservação.

## Testes realizados nesta entrega
- Estrutura de pastas e arquivos verificada.
- Endpoints conferidos com o `server.js` do pacote de referência.
- Não foi possível executar Unity ou compilar C# neste ambiente; portanto, não declarar build ou teste em dispositivo.

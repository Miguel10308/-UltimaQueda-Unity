# Plano de migração segura

## 1. Estrutura Unity (entrega atual)
- Criar projeto Unity leve para Android.
- Adicionar cliente HTTP para as rotas existentes de autenticação, validação de sessão e salvamento.
- Não alterar o servidor nem o banco.

## 2. Prova de integração (próxima etapa)
- Criar cena de login simples.
- Validar login com uma conta de teste já existente, sem criar nem redefinir conta.
- Comparar `gameData` recebido e salvo antes/depois; usar cópia de segurança e nunca testar com progresso importante inicialmente.
- Completar serialização JSON sem descartar campos desconhecidos.

## 3. Protótipo jogável (scripts iniciais adicionados)
- `ThirdPersonMotor.cs`: movimento relativo à câmera, corrida e salto.
- `ThirdPersonAnimationDriver.cs`: envia velocidade horizontal, estado no chão, velocidade vertical e corrida ao Animator do personagem.
- `Assets/Editor/SoldierFbxSetup.cs`: ferramenta do Editor para configurar o FBX como Humanoid e importar materiais. Não exige nomes de clipes específicos e ignora parâmetros ausentes.
- `ThirdPersonCamera.cs`: câmera de acompanhamento em terceira pessoa.
- `MobileJoystick.cs` e `MobileActionButton.cs`: entrada por toque para joystick, corrida e salto.
- `GameplayBootstrap.cs`: cria um cenário de treino provisório, personagem capsule, câmera e interface touch em runtime.
- Para experimentar: crie uma cena chamada `Gameplay`, adicione um GameObject vazio chamado `GameplayBootstrap` e anexe o script `UltimaQueda.Bootstrap.GameplayBootstrap`. Adicione essa cena às Build Settings para Android.
- Esta entrega contém os scripts-base; a cena ainda precisa ser montada/importada e testada no Unity Editor.
- Movimento, corrida e salto estão no protótipo. A passagem por janela fica para uma subetapa posterior, depois da validação da movimentação.

## 4. Conteúdo e multiplayer
- Importar o FBX do soldado em `Assets/Models/Characters/` e manter as pastas de texturas junto dele.
- Colocar o FBX extraído em `Assets/Models/Characters/` (preservando as pastas de texturas).
- No Unity Editor, executar `Ultima Queda > Preparar FBX do Soldado`; o utilitário `Assets/Editor/SoldierFbxSetup.cs` configura o primeiro FBX encontrado como Humanoid e importa materiais. Conferir a aba Rig e o Avatar depois da reimportação.
- No objeto raiz `Player`, manter o `CharacterController` e `ThirdPersonMotor`; colocar o modelo FBX como filho visual, adicionar um `Animator` ao modelo e `ThirdPersonAnimationDriver` ao objeto raiz.
- Criar um Animator Controller com os parâmetros `Speed` (float), `IsGrounded` (bool), `VerticalSpeed` (float) e `Sprint` (bool); conectar clipes compatíveis com o rig importado. O driver apenas fornece os parâmetros, não cria nem inventa clipes.
- Importar modelos/animações otimizados.
- Definir autoridade de servidor e protocolo de sincronização para até 16 jogadores.
- Não confiar em dados de administrador enviados pelo cliente; o servidor continua sendo a autoridade.

## 5. Android e validação
- Ajustar qualidade para aparelho com 4 GB RAM.
- Testar consumo de memória, rede, reconexão e login.
- Só considerar substituição do HTML depois de aprovação explícita do proprietário e testes de regressão.

## Regras de segurança de dados
- Não executar `DROP`, `TRUNCATE`, recriação de tabelas ou reset de progresso.
- Não armazenar senha em texto puro.
- Não incluir `JWT_SECRET`, `DATABASE_URL` ou chaves de ativação no cliente Unity.
- Não publicar nem implantar automaticamente.

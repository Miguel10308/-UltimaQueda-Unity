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
- `GameplayBootstrap.cs`: inicializa o mapa de treino, jogador, câmera e interface touch em runtime.
- `TrainingMapBuilder.cs`: monta um blockout 3D leve com terreno, trilha central, três estruturas de treino com interior acessível e entrada, coberturas, árvores, rochas, colinas de limite, iluminação e neblina. Os objetos geométricos são marcadores provisórios, não modelos finais realistas; devem ser substituídos por assets 3D otimizados quando estiverem disponíveis. Os objetos ficam agrupados em `TrainingMap`, e o gerador evita duplicar o mapa se for chamado novamente. O campo `Character Model Prefab` recebe o prefab 3D real no Inspector; não cria mais uma cápsula como personagem de substituição. O prefab deve ter um `Animator` e ficar alinhado ao pivô do jogador.
- Para experimentar: crie uma cena chamada `Gameplay`, adicione um GameObject vazio chamado `GameplayBootstrap` e anexe o script `UltimaQueda.Bootstrap.GameplayBootstrap`. Adicione essa cena às Build Settings para Android.
- Esta entrega contém os scripts-base e o gerador do blockout; a cena Gameplay ainda precisa ser criada, receber o componente GameplayBootstrap, ser adicionada às Build Settings e testada no Unity Editor. A revisão pelo GitHub não substitui compilação nem teste em aparelho.
- Movimento, corrida e salto estão no protótipo. A passagem por janela fica para uma subetapa posterior, depois da validação da movimentação.

## 3.1 Mapa principal Battle Royale (blockout inicial)
- `Assets/Scripts/Bootstrap/BattleRoyaleMapBuilder.cs` cria um mapa separado de aproximadamente 320 x 320 metros, com centro de estradas, bairro urbano, zona industrial, floresta, campos abertos e pontos de referência.
- O gerador é independente do mapa de treino. Para experimentar, no `GameplayBootstrap.CreateWorld()`, substitua temporariamente `TrainingMapBuilder.Build();` por `BattleRoyaleMapBuilder.Build();`. Não use os dois geradores juntos na mesma cena.
- A geometria atual é blockout de protótipo, não arte 3D final. O mapa ainda precisa de modelos otimizados, colisões revisadas, navegação, pontos de spawn e teste de desempenho no Unity/Android.
- Detalhamento adicional do blockout: entradas frontais abertas nos prédios, postes de iluminação, calçadas, contêineres industriais, cerca simples e rochas na borda da floresta. Esses elementos continuam sendo primitivas provisórias.
- Identidade visual inicial das regiões: Vila Aurora, Pátio Ferroviário, Mata do Pinhal, Campo do Sul e Torre da Serra, com placas e marcos próprios. A entrada frontal dos prédios foi mantida livre no blockout.
- Passagem visual das construções: faixas e pilares de fachada, cornijas, platibandas de telhado, respiros, molduras de janelas, vidros escuros, batentes e degraus de entrada. As portas permanecem sem folha para manter a passagem livre no protótipo. Os detalhes usam primitivas e materiais simples, ainda sem texturas PBR ou modelos finais.
- Primeiro passe de interiores: balcão, mesa, parede interna e piso superior simplificado em edifícios maiores. A altura do cabeçalho da entrada foi corrigida para manter uma abertura de porta de tamanho coerente. Esses interiores ainda são blockout e precisam de revisão de colisões e circulação no Unity.
- O mapa não foi conectado automaticamente ao GameplayBootstrap para preservar o mapa de treino já existente.
- Revisão adicional do gerador: implementados os métodos de moldura de janela e identificação dos distritos que já eram chamados pelo código; adicionadas placas com nomes das regiões, variações de fachada entre edifícios urbanos e industriais, portas de carga decorativas e toldos baixos. Materiais de acabamento agora são compartilhados para reduzir instâncias duplicadas.
- Interiores revisados para manter um corredor central mais livre: edifícios industriais recebem prateleiras e caixas, construções urbanas recebem balcão e mesa, e prédios altos usam degraus individuais e um piso superior parcial em vez de um bloco maciço. Ainda é necessário validar colisões, alturas e circulação dentro do Unity Editor.

## 4. Conteúdo e multiplayer
- Importar o FBX do soldado em `Assets/Models/Characters/` e manter as pastas de texturas junto dele.
- Colocar o FBX extraído em `Assets/Models/Characters/` (preservando as pastas de texturas).
- No Unity Editor, executar `Ultima Queda > Preparar FBX do Soldado`; o utilitário `Assets/Editor/SoldierFbxSetup.cs` configura o primeiro FBX encontrado como Humanoid e importa materiais. Conferir a aba Rig e o Avatar depois da reimportação.
- Arrastar o prefab do personagem para o campo `Character Model Prefab` do componente `GameplayBootstrap`. No runtime, o modelo será instanciado como filho visual do jogador. O objeto raiz mantém `CharacterController`, `ThirdPersonMotor` e `ThirdPersonAnimationDriver`; o modelo filho precisa conter um `Animator`.
- Criar um Animator Controller com os parâmetros `Speed` (float), `IsGrounded` (bool), `VerticalSpeed` (float) e `Sprint` (bool); conectar clipes compatíveis com o rig importado. O driver apenas fornece os parâmetros, não cria nem inventa clipes.
- Importar modelos/animações otimizados.
- `Assets/Scripts/Gameplay/BattleRoyaleMatchSettings.cs` define até 30 jogadores e mínimo de 1 para iniciar. Inclui os modos Solo (1 por equipe), Duo (2) e Squad (4), com cálculo de quantidade de equipes e validação local do limite. Em partidas Duo/Squad, a última equipe pode ficar incompleta quando o total não for divisível pelo tamanho da equipe. Isso é configuração local, não habilita matchmaking nem multiplayer sozinho; o servidor precisará aplicar as mesmas regras.
- Base de salas Relay adicionada: `Packages/manifest.json` inclui Netcode for GameObjects 2.0.0 e Multiplayer Services 2.5.1, versões listadas para Unity 6000.0. `RelayMultiplayerManager.cs` cria salas, gera código, entra por código e limita a 30 participantes contando o host. O Relay usa Unity Authentication.
- `GameplayBootstrap.cs` agora cria botões Solo, Duo, Squad, campo de código, Entrar e Sair. Os controles touch de joystick, corrida e salto aceitam `NetworkPlayerMotor`. O jogador de rede recebe ID de equipe no servidor, replicado por NetworkVariable. Em Duo/Squad, a equipe é atribuída por ordem de conexão; não há ainda tela de equipe ou convite separado.
- O prefab de rede é criado no Unity Editor pelo menu `Ultima Queda > Criar prefab de rede`, em `Assets/Resources/NetworkPlayer.prefab`. O jogo tenta carregá-lo automaticamente. O prefab agora recebe `ProceduralSoldierVisual.cs`, que constrói em runtime um soldado tático low-poly com capacete, visor, máscara, colete, carregadores, mochila, braços, luvas, pernas, joelheiras e botas. As peças são primitivas 3D separadas, sem depender de FBX ou texturas externas. O visual é uma primeira versão estática: ainda não tem rig, animações, mãos articuladas nem detalhes PBR; essas melhorias podem entrar em atualizações futuras.
- Vinculação UGS manual obrigatória: abrir o projeto no Unity Editor, entrar em `Edit > Project Settings > Services`, selecionar ou criar um projeto na Unity Dashboard e concluir `Link project`. Depois, no Dashboard, habilitar Authentication e Relay para o projeto e selecionar o ambiente correto. O Project ID pertence à conta do proprietário e não deve ser inventado nem compartilhado em público.
- O Relay é um serviço externo sujeito aos limites e condições de uso da Unity. Conferir os limites atuais antes de convidar jogadores.
- Ainda não foram sincronizados mapa, estado da partida, inventário ou outros sistemas do jogo. Não há matchmaking automático nem servidor dedicado nesta etapa. É uma base inicial de sala com host jogador, não uma infraestrutura de battle royale pronta.
- Testar primeiro com duas instâncias/aparelhos, depois validar até 30 participantes, reconexão, latência, consumo de rede e desempenho Android antes de liberar partidas cheias.
- Não confiar em dados de administrador enviados pelo cliente; o servidor continua sendo a autoridade.

## 5. Modelos 3D e personagens
- O projeto agora tem duas opções de visual: o soldado procedural gerado por código (`Assets/Scripts/Characters/ProceduralSoldierVisual.cs`) para o prefab de rede, e o utilitário de importação Humanoid para quando um FBX real estiver disponível. O repositório ainda não contém um FBX real do soldado nem clipes de animação finais.
- Um FBX válido precisa ser gerado/exportado por uma ferramenta 3D e enviado com suas texturas. O código pode automatizar parte da importação no Unity Editor, mas não substitui a malha 3D, materiais, rig e animações.

## 6. Android e validação
- Ajustar qualidade para aparelho com 4 GB RAM.
- Testar consumo de memória, rede, reconexão e login.
- Só considerar substituição do HTML depois de aprovação explícita do proprietário e testes de regressão.

## Regras de segurança de dados
- Não executar `DROP`, `TRUNCATE`, recriação de tabelas ou reset de progresso.
- Não armazenar senha em texto puro.
- Não incluir `JWT_SECRET`, `DATABASE_URL` ou chaves de ativação no cliente Unity.
- Não publicar nem implantar automaticamente.

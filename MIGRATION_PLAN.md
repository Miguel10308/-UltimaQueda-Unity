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

## 3. Protótipo jogável
- Cena de treinamento pequena, personagem capsule provisório, câmera terceira pessoa e controles touch.
- Movimento, corrida, salto e passagem por janela como ações de gameplay.

## 4. Conteúdo e multiplayer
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

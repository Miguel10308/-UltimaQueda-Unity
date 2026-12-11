# Última Queda - Godot Prototype

Projeto 3D para Android desenvolvido em Godot 4, usando o renderer Mobile.

## Estado desta versão

Esta branch contém uma primeira fatia jogável em desenvolvimento:
- mapa urbano de treinamento com ruas, calçadas, prédios e interiores;
- personagem provisório 3D criado por geometria procedural;
- câmera em terceira pessoa e movimentação por toque;
- corrida e salto;
- avião de transporte cenográfico, início de queda, paraquedas e aterrissagem;
- janelas interativas com quebra visual;
- elementos urbanos e iluminação básica.

## Controles no celular

- Toque e arraste no lado esquerdo: movimentar.
- Arraste no lado direito: controlar a câmera.
- Botões na tela: iniciar queda, paraquedas, pular, quebrar janela e correr.

## Abrir no Godot

1. Baixe esta branch do repositório.
2. Extraia o arquivo ZIP.
3. No Godot 4, importe a pasta `GodotPrototype` como projeto.
4. Abra a cena principal `res://Scenes/Main.tscn`.

## Limitações conhecidas

- O personagem atual é um modelo provisório procedural, não o modelo FBX final.
- O multiplayer e as partidas com até 30 jogadores ainda não estão implementados.
- Não há ainda sistema completo de lobby, inventário, progressão ou combate.
- O projeto precisa ser executado no Godot e testado em aparelhos Android reais para validar colisões, interface, desempenho e exportação.
- Recursos visuais e animações ainda serão refinados.

Esta branch é uma base de protótipo jogável, não uma versão final nem uma build Android pronta para distribuição.

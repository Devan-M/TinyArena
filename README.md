# TinyArena

<p align="center">
  <img src="docs/logo.png" width="220" alt="TinyArena">
</p>

<p align="center">
  <strong>Sobreviva. Combata. Colete. Explore.</strong>
</p>

![Version](https://img.shields.io/badge/version-1.0.0-blue)
![Unity](https://img.shields.io/badge/Unity-6-black)
![C#](https://img.shields.io/badge/C%23-Programming-purple)
![Platform](https://img.shields.io/badge/platform-Windows-lightgrey)
![Status](https://img.shields.io/badge/status-completed-green)
![License](https://img.shields.io/badge/license-MIT-green)

## Sobre o projeto

TinyArena é um jogo 2D de sobrevivência, combate e coleta de recursos, desenvolvido em Unity 6 e C#, com ambientação medieval em pixel art.

O jogador controla um guerreiro em um mundo gerado proceduralmente, enfrentando inimigos, coletando recursos e buscando sobreviver pelo maior tempo possível enquanto a dificuldade aumenta progressivamente.

O projeto foi desenvolvido com foco na modularização dos sistemas, organização do código, integração de componentes e aplicação prática de conceitos de desenvolvimento de jogos.

## Capturas de tela

### Menu principal

![Menu principal](docs/screenshots/main-menu.png)

### Gameplay

![Gameplay](docs/screenshots/gameplay.png)

### Combate

![Combate](docs/screenshots/combat.png)

### Coleta de recursos

![Recursos](docs/screenshots/resources.png)

### Menu de pausa

![Pause](docs/screenshots/pause.png)

### Game Over

![Game Over](docs/screenshots/game-over.png)

## Funcionalidades

- Mundo procedural com expansão contínua.
- Seleção de personagem entre quatro cores.
- Movimentação e combate em tempo real.
- Inteligência artificial dos inimigos.
- Geração dinâmica de inimigos.
- Sistema de vida e aplicação de dano.
- Coleta de madeira e ouro.
- Persistência do estado dos recursos durante a partida.
- Sistema de pontuação.
- Dificuldade progressiva.
- Interface HUD com indicadores em tempo real.
- Menu principal e menu de pausa.
- Tela de Game Over com estatísticas da partida.
- Música ambiente e efeitos sonoros.
- Animações de movimento, ataque e morte.
- Reinicialização da partida e retorno ao menu principal.

## Controles

| Tecla | Ação |
|---|---|
| W, A, S, D | Movimentação |
| Setas direcionais | Movimentação alternativa |
| Botão esquerdo do mouse | Ataque |
| ESC | Pausar ou retomar a partida |

## Tecnologias utilizadas

- Unity 6 — 6000.3.27f2
- C#
- Universal Render Pipeline (URP)
- Unity Tilemap
- Unity Animator
- Unity Physics 2D
- Unity UI
- Git
- GitHub
- Git LFS

## Arquitetura

O projeto utiliza uma arquitetura modular baseada em componentes, separando as responsabilidades dos principais sistemas.

| Sistema | Responsabilidade |
|---|---|
| Core | Gerenciamento dos estados e fluxo do jogo |
| Player | Movimentação e controle do jogador |
| Combat | Ataques, dano e vida |
| Enemies | Inteligência artificial e geração de inimigos |
| World | Geração procedural do cenário |
| Resources | Coleta e gerenciamento de recursos |
| Progression | Pontuação e dificuldade progressiva |
| UI | Menus, HUD e resultados |
| Audio | Música e efeitos sonoros |
| Effects | Efeitos visuais e animações de morte |

### Conceitos aplicados

- Programação orientada a objetos.
- Arquitetura baseada em componentes.
- Separação de responsabilidades.
- Comunicação orientada a eventos.
- Padrão Singleton para gerenciamento centralizado.
- Máquinas de estados.
- Geração procedural.
- Gerenciamento dinâmico de entidades.
- Reutilização de prefabs.
- Serialização de propriedades pelo Inspector.

## Como jogar

1. Acesse a seção [Releases](https://github.com/Devan-M/TinyArena/releases).
2. Baixe a versão para Windows.
3. Extraia todos os arquivos do pacote ZIP.
4. Execute `TinyArena.exe`.
5. Escolha seu personagem e inicie a partida.

Não é necessário instalar o Unity para jogar.

## Como executar o projeto no Unity

Pré-requisitos:

- Unity Hub.
- Unity 6000.3.27f2.
- Git.
- Git LFS.

Clone o repositório:

```bash
git lfs install
git clone https://github.com/Devan-M/TinyArena.git
cd TinyArena
git lfs pull
```

Adicione o projeto ao Unity Hub, abra-o utilizando a versão indicada do Unity e execute a cena MainMenu.

## Validação

A versão 1.0.0 foi submetida a 31 verificações manuais de aceitação no executável Windows, abrangendo:

| Categoria | Resultado |
|---|---|
| Inicialização e menu | 6/6 |
| Gameplay | 8/8 |
| Interface e áudio | 6/6 |
| Fluxo de jogo | 8/8 |
| Estabilidade | 3/3 |
| **Total** | **31/31** |

Também foi realizada uma inspeção do log do executável, sem ocorrências dos termos de erro pesquisados.

## Créditos

| Asset | Autor |
|---|---|
| Tiny Swords — versão antiga CC0 | Pixel Frog |
| RPG Audio | Kenney |
| Impact Sounds | Kenney |
| Interface Sounds | Kenney |
| The Bard's Tale | RandomMind |
| Ícone TinyArena | Gerado com auxílio de inteligência artificial |

Consulte [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) para informações sobre os assets de terceiros.

## Possíveis melhorias futuras

- Novas classes de personagens.
- Novos tipos de inimigos.
- Sistema de evolução de atributos.
- Sistema de equipamentos.
- Novos biomas.
- Configurações de áudio e vídeo.
- Ranking de pontuações.
- Otimizações de desempenho.

## Licença

O código-fonte próprio deste projeto está licenciado
sob a licença MIT.

Consulte o arquivo [LICENSE](LICENSE) para mais detalhes.

Os assets de terceiros permanecem sujeitos às suas
respectivas licenças, conforme documentado em
[THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

## Autor

**Devan Marçal**

- GitHub: [Devan-M](https://github.com/Devan-M)

---

TinyArena — Desenvolvido em Unity e C# — 2026.

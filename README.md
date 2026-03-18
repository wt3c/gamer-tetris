# 🎮 Tetris Terminal

Jogo Tetris clássico rodando diretamente no terminal, desenvolvido em C# (.NET 8).

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![Testes](https://img.shields.io/badge/testes-78%20passando-brightgreen)
![Plataforma](https://img.shields.io/badge/plataforma-Linux%20%7C%20Windows%20%7C%20macOS-blue)

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Instalação

```bash
git clone git@github.com:wt3c/gamer-tetris.git
cd gamer-tetris
```

## Executar

```bash
dotnet run
```

## Testes

```bash
dotnet test
```

## Controles

| Tecla | Ação |
|---|---|
| `←` / `→` ou `A` / `D` | Mover peça |
| `↑` ou `W` | Girar (horário) |
| `Z` | Girar (anti-horário) |
| `↓` ou `S` | Descer |
| `Espaço` | Hard drop |
| `C` | Guardar peça (hold) |
| `P` | Pausar / retomar |
| `M` | Ativar / desativar som |
| `Q` / `Esc` | Sair |

## Funcionalidades

- **7 peças** (I, O, T, S, Z, J, L) com todas as rotações
- **Ghost piece** — mostra onde a peça vai pousar
- **Wall kick** — ajuste automático ao girar perto das bordas
- **Hard drop** — solta a peça instantaneamente
- **Hold piece** — guarda uma peça para usar depois
- **Animação de limpeza** — flash nas linhas antes de removê-las
- **Sistema de pontuação** clássico com multiplicador por nível
- **High score** — salva os 10 melhores recordes em `~/.tetris_scores`
- **Sons** via `Console.Beep` (lock, limpeza, tetris, level up, game over)
- **Pausa**

## Pontuação

| Linhas | Pontos (× nível) |
|---|---|
| 1 | 100 |
| 2 | 300 |
| 3 | 500 |
| 4 (Tetris!) | 800 |

A cada 10 linhas eliminadas o nível sobe e a velocidade aumenta.

## Arquitetura

```
├── Models/         # Board, Tetromino, GameState
├── Game/           # TetrisGame — lógica e máquina de estados
├── Input/          # Leitura de teclas e mapeamento de ações
├── Rendering/      # Renderização no console
├── Services/       # HighScoreService, SoundService
└── Tetris.Tests/   # 78 testes xUnit
```

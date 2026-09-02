# DesafioMatematico

Jogo de desafio matemático desenvolvido para o TDE 02 da disciplina de
Programação para Dispositivos Móveis, como melhoria da versão feita em aula.

## Como funciona

O jogador escolhe as operações (adição, subtração, multiplicação e divisão)
e o nível de dificuldade, e responde 10 questões por partida. Cada questão
tem um timer de 30 segundos com barra de progresso que muda de cor quando
o tempo está acabando (verde → laranja → vermelho).

Níveis de dificuldade:

- **Fácil**: números de 1 a 10
- **Médio**: números de 1 a 50
- **Difícil**: números de 1 a 100

## Pontuação

Os pontos de cada questão dependem da dificuldade (10/20/30 pontos base)
mais um bônus de velocidade de 1 ponto por segundo restante no timer.
Ou seja, quanto mais rápido responder, mais pontos.

No final da partida o app mostra as estatísticas (acertos, erros e pontuação)
com uma classificação de performance: Excelente, Muito bom, Bom, Regular
ou Precisa melhorar.

## Detalhes de implementação

- Validação de entrada: só aceita números no campo de resposta
- Divisões sempre exatas (resposta inteira)
- Feedback imediato com imagem de acerto/erro após cada resposta
- Questões geradas aleatoriamente a partir das operações selecionadas

## Tecnologias

- .NET MAUI (net9.0-android)
- C# / XAML

## Como rodar

Precisa do .NET SDK 9 com o workload `maui-android` instalado e o Android
SDK configurado. Depois é só:

```
dotnet build -f net9.0-android
```

ou abrir o projeto no Visual Studio e rodar em um emulador/dispositivo Android.

## Prints

Configuração da partida, tela de questão com o timer e validação de
resposta vazia:

![Configuração da partida](docs/desafio-01-config.png)
![Questão durante a partida](docs/desafio-02-questao.png)
![Validação de resposta](docs/desafio-03-feedback.png)

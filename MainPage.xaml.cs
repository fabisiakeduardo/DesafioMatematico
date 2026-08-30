namespace DesafioMatematico
{
    public partial class MainPage : ContentPage
    {
        // ===== Configuração da partida =====
        const int TOTAL_QUESTOES = 10;
        const int TEMPO_POR_QUESTAO = 30; // segundos

        // ===== Estado do jogo =====
        int iNumero1 = 0;
        int iNumero2 = 0;
        double fRespostaCorreta = 0.0;

        int iQuestaoAtual = 0;
        int iAcertos = 0;
        int iErros = 0;
        int iPontos = 0;

        int iLimiteMaximo = 10;   // Fácil: 1-10 | Médio: 1-50 | Difícil: 1-100
        int iPontosBase = 10;     // pontos por acerto conforme dificuldade

        int iTempoRestante = TEMPO_POR_QUESTAO;
        IDispatcherTimer? timer = null;

        bool aguardandoProxima = false;

        Random rand = new Random();

        public MainPage()
        {
            InitializeComponent();
            pickerDificuldade.SelectedIndex = 0;
        }

        // =====================================================
        //  INÍCIO DA PARTIDA
        // =====================================================
        private async void btIniciar_Clicked(object sender, EventArgs e)
        {
            // Pelo menos uma operação deve estar selecionada
            if (!chkSoma.IsChecked && !chkSubtracao.IsChecked &&
                !chkMultiplicacao.IsChecked && !chkDivisao.IsChecked)
            {
                await DisplayAlert("Atenção", "Selecione pelo menos uma operação!", "OK");
                return;
            }

            // Define dificuldade: faixa de números e pontuação base
            switch (pickerDificuldade.SelectedIndex)
            {
                case 0: iLimiteMaximo = 10;  iPontosBase = 10; break;
                case 1: iLimiteMaximo = 50;  iPontosBase = 20; break;
                case 2: iLimiteMaximo = 100; iPontosBase = 30; break;
                default: iLimiteMaximo = 10; iPontosBase = 10; break;
            }

            // Zera o estado da partida
            iQuestaoAtual = 0;
            iAcertos = 0;
            iErros = 0;
            iPontos = 0;

            layoutConfig.IsVisible = false;
            layoutFinal.IsVisible = false;
            layoutJogo.IsVisible = true;

            ProximaQuestao();
        }

        // =====================================================
        //  GERAÇÃO DE QUESTÕES
        // =====================================================
        private void GerarQuestao()
        {
            // Sorteia apenas entre as operações selecionadas
            var operacoes = new List<char>();
            if (chkSoma.IsChecked) operacoes.Add('+');
            if (chkSubtracao.IsChecked) operacoes.Add('-');
            if (chkMultiplicacao.IsChecked) operacoes.Add('*');
            if (chkDivisao.IsChecked) operacoes.Add('÷');

            char op = operacoes[rand.Next(operacoes.Count)];

            iNumero1 = rand.Next(1, iLimiteMaximo + 1);
            iNumero2 = rand.Next(1, iLimiteMaximo + 1);

            switch (op)
            {
                case '+':
                    fRespostaCorreta = iNumero1 + iNumero2;
                    break;

                case '-':
                    fRespostaCorreta = iNumero1 - iNumero2;
                    break;

                case '*':
                    fRespostaCorreta = iNumero1 * iNumero2;
                    break;

                case '÷':
                    // Gera divisão exata: sorteia divisor e quociente,
                    // e calcula o dividendo (resposta sempre inteira)
                    iNumero2 = rand.Next(1, Math.Min(iLimiteMaximo, 12) + 1);
                    int quociente = rand.Next(1, 13);
                    iNumero1 = iNumero2 * quociente;
                    fRespostaCorreta = quociente;
                    break;
            }

            lb1.Text = iNumero1.ToString();
            lb2.Text = op.ToString();
            lb3.Text = iNumero2.ToString();
        }

        // =====================================================
        //  TIMER DE 30 SEGUNDOS POR QUESTÃO
        // =====================================================
        private void IniciarTimer()
        {
            PararTimer();

            iTempoRestante = TEMPO_POR_QUESTAO;
            AtualizarVisualTimer();

            timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) =>
            {
                iTempoRestante--;
                AtualizarVisualTimer();

                // Tempo esgotado: conta como erro e passa para a próxima
                if (iTempoRestante <= 0)
                {
                    iErros++;
                    lbFeedback.Text = $"Tempo esgotado! A resposta era {FormatarNumero(fRespostaCorreta)}.";
                    lbFeedback.TextColor = Colors.OrangeRed;
                    imR.Source = "loose.png";
                    AguardarEAvancar();
                }
            };
            timer.Start();
        }

        private void PararTimer()
        {
            if (timer != null)
            {
                timer.Stop();
                timer = null;
            }
        }

        private void AtualizarVisualTimer()
        {
            lbTimer.Text = $"{Math.Max(iTempoRestante, 0)}s";
            pbTimer.Progress = (double)Math.Max(iTempoRestante, 0) / TEMPO_POR_QUESTAO;

            // Muda de cor quando o tempo está acabando
            if (iTempoRestante <= 10)
                lbTimer.TextColor = Colors.Red;
            else if (iTempoRestante <= 20)
                lbTimer.TextColor = Colors.Orange;
            else
                lbTimer.TextColor = Colors.Green;
        }

        // =====================================================
        //  FLUXO DA PARTIDA
        // =====================================================
        private void ProximaQuestao()
        {
            if (iQuestaoAtual >= TOTAL_QUESTOES)
            {
                EncerrarPartida();
                return;
            }

            iQuestaoAtual++;
            aguardandoProxima = false;

            lbProgresso.Text = $"Questão {iQuestaoAtual}/{TOTAL_QUESTOES}";
            lbFeedback.Text = "";
            imR.Source = "question.png";
            txR.Text = "";
            txR.IsEnabled = true;
            btOK.IsEnabled = true;

            GerarQuestao();
            IniciarTimer();
        }

        private async void btOK_Clicked(object sender, EventArgs e)
        {
            if (aguardandoProxima)
                return;

            // Validação de entrada: campo vazio
            if (string.IsNullOrWhiteSpace(txR.Text))
            {
                await DisplayAlert("Atenção", "Digite uma resposta antes de conferir!", "OK");
                return;
            }

            // Validação de entrada: apenas números são aceitos
            if (!double.TryParse(txR.Text, out double fResposta))
            {
                await DisplayAlert("Erro", "Digite um número válido!", "OK");
                return;
            }

            PararTimer();

            // Feedback imediato: correta ou incorreta
            if (Math.Abs(fResposta - fRespostaCorreta) < 0.0001)
            {
                iAcertos++;

                // Pontuação: base da dificuldade + bônus por velocidade
                int bonus = iTempoRestante; // 1 ponto por segundo restante
                int ganho = iPontosBase + bonus;
                iPontos += ganho;

                lbPontos.Text = $"Pontos: {iPontos}";
                lbFeedback.Text = $"Correto! +{ganho} pts ({iPontosBase} base + {bonus} velocidade)";
                lbFeedback.TextColor = Colors.Green;
                imR.Source = "win.png";
            }
            else
            {
                iErros++;
                lbFeedback.Text = $"Incorreto! A resposta era {FormatarNumero(fRespostaCorreta)}.";
                lbFeedback.TextColor = Colors.Red;
                imR.Source = "loose.png";
            }

            AguardarEAvancar();
        }

        // Aguarda 2 segundos para o jogador ver o feedback
        // e avança para a próxima questão
        private async void AguardarEAvancar()
        {
            aguardandoProxima = true;
            PararTimer();
            txR.IsEnabled = false;
            btOK.IsEnabled = false;

            await Task.Delay(2000);

            ProximaQuestao();
        }

        // =====================================================
        //  ENCERRAMENTO E ESTATÍSTICAS FINAIS
        // =====================================================
        private void EncerrarPartida()
        {
            PararTimer();

            layoutJogo.IsVisible = false;
            layoutFinal.IsVisible = true;

            lbFinalAcertos.Text = $"Acertos: {iAcertos} de {TOTAL_QUESTOES}";
            lbFinalErros.Text = $"Erros: {iErros} de {TOTAL_QUESTOES}";
            lbFinalPontos.Text = $"Pontuação final: {iPontos} pontos";

            // Classificação de performance conforme percentual de acertos
            double percentual = (double)iAcertos / TOTAL_QUESTOES * 100.0;
            string classificacao;

            if (percentual >= 90)
                classificacao = "Excelente! Você é um mestre da matemática!";
            else if (percentual >= 70)
                classificacao = "Muito bom! Ótimo desempenho!";
            else if (percentual >= 50)
                classificacao = "Bom! Continue praticando!";
            else if (percentual >= 30)
                classificacao = "Regular. Treine mais um pouco!";
            else
                classificacao = "Precisa melhorar. Não desista!";

            lbClassificacao.Text = $"Classificação: {classificacao}";
        }

        private void btReiniciar_Clicked(object sender, EventArgs e)
        {
            layoutFinal.IsVisible = false;
            layoutJogo.IsVisible = false;
            layoutConfig.IsVisible = true;
        }

        // Formata números sem casas decimais desnecessárias
        private string FormatarNumero(double valor)
        {
            if (valor == Math.Floor(valor))
                return ((long)valor).ToString();
            return valor.ToString("F2");
        }
    }
}

using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace Atividade12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            const int LINHAS = 3;
            const int COLUNAS = 4;

            int[,] matriz = new int[LINHAS, COLUNAS]
            {
                {1, 2, 3, 4},
                {5, 6, 7, 8},
                {9, 10, 11, 12}
            };

            int linhaDesejada = -1;
            bool entradaValida = false;

            long somaLinha = 0;

            while (!entradaValida)
            {
                string entrada = Interaction.InputBox("Digite o indice da linha que deseja somar (0, 1 ou 2):",
                    "Selecao de Linha",
                    "0"
                );

                if (string.IsNullOrEmpty(entrada))
                {
                    MessageBox.Show("Operacao cancelada pelo usuario.", "Aviso");
                    return;
                }

                if (int.TryParse(entrada, out int linha) && linha >= 0 && linha < LINHAS)
                {
                    linhaDesejada = linha;
                    entradaValida = true;
                }
                else
                {
                    MessageBox.Show("Entrada invalida. Digite 0, 1 ou 2.", "Erro de Entrada");
                }
            }

            for (int j = 0; j < COLUNAS; j++)
            {
                somaLinha += matriz[linhaDesejada, j];
            }

            string representacaoMatriz = "";
            for (int i = 0; i < LINHAS; i++)
            {
                representacaoMatriz += (i == linhaDesejada ? "-> " : "   ");
                representacaoMatriz += "{ ";
                for (int j = 0; j < COLUNAS; j++)
                {
                    representacaoMatriz += $"{matriz[i, j],3}{(j < COLUNAS - 1 ? ", " : "")}";
                }
                representacaoMatriz += " }\n";
            }

            string mensagem = "Soma de Elementos por Linha\n";
            mensagem += $"A matriz 3x4 inicializada:\n{representacaoMatriz}\n";
            mensagem += "\n";
            mensagem += $"Linha Escolhida (indice): {linhaDesejada}\n";
            mensagem += $"Soma Total dos Elementos na Linha {linhaDesejada}: {somaLinha}";
            mensagem += "\n";

            MessageBox.Show(mensagem, "Resultado da Soma da Linha");
        }
    }
}
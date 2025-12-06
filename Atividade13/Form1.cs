using System;
using System.Text;
using System.Windows.Forms;

namespace Atividade13
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            const int LINHAS_ORIGINAL = 2;
            const int COLUNAS_ORIGINAL = 3;
            
            int[,] matrizOriginal = new int[LINHAS_ORIGINAL, COLUNAS_ORIGINAL]
            {
                {1, 2, 3},
                {4, 5, 6}
            };

            
            const int LINHAS_TRANSPOSTA = COLUNAS_ORIGINAL;
            const int COLUNAS_TRANSPOSTA = LINHAS_ORIGINAL;

            
            int[,] matrizTransposta = new int[LINHAS_TRANSPOSTA, COLUNAS_TRANSPOSTA];

            for (int i = 0; i < LINHAS_ORIGINAL; i++)
            {
                for (int j = 0; j < COLUNAS_ORIGINAL; j++)
                {
                    matrizTransposta[j, i] = matrizOriginal[i, j];
                }
            }

            Func<int[,], int, int, string> formatarMatriz = (matriz, linhas, colunas) =>
            {
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < linhas; i++)
                {
                    sb.Append("{ ");
                    for (int j = 0; j < colunas; j++)
                    {
                        sb.Append($"{matriz[i, j],2}{(j < colunas - 1 ? ", " : "")}");
                    }
                    sb.AppendLine(" }");
                }
                return sb.ToString();
            };

            
            string mensagem = "\n";

            mensagem += $"Matriz Original ({LINHAS_ORIGINAL} x {COLUNAS_ORIGINAL}):\n";
            mensagem += formatarMatriz(matrizOriginal, LINHAS_ORIGINAL, COLUNAS_ORIGINAL);

            mensagem += "\n";

            mensagem += $"Matriz Transposta ({LINHAS_TRANSPOSTA} x {COLUNAS_TRANSPOSTA}):\n";
            mensagem += formatarMatriz(matrizTransposta, LINHAS_TRANSPOSTA, COLUNAS_TRANSPOSTA);

            mensagem += "\n";
            mensagem += "A transposta gerada trocando-se linhas por colunas (Original[i, j] -> Transposta[j, i]).";

            
            MessageBox.Show(mensagem, "Calculo da Matriz Transposta");
        }
    }
}
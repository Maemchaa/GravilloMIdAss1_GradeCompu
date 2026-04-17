using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MIdAss1_GradeCompu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private double ComputePercent(double score, double total)
        {
            return (score / total) * 60 + 40;
        }

        
        private double GetValue(TextBox txtScore, TextBox txtTotal)
        {
            double score, total;

            try
            {
                score = double.Parse(txtScore.Text);
                total = double.Parse(txtTotal.Text);

                
                if (score < 0 || total < 0)
                {
                    throw new Exception("Values must not be negative.");
                }

                if (score > total)
                {
                    throw new Exception("Score cannot be greater than Total.");
                }

                if (total == 0)
                {
                    throw new DivideByZeroException();
                }

                return ComputePercent(score, total);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.");
                throw;
            }
        }

       
        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
               

                double[] prelimClassPerf =
                {
                    GetValue(txtPrelimAssign1Score, txtPrelimAssign1Total),
                    GetValue(txtPrelimAssign2Score, txtPrelimAssign2Total),
                    GetValue(txtPrelimSeat1Score, txtPrelimSeat1Total),
                    GetValue(txtPrelimSeat2Score, txtPrelimSeat2Total),
                    GetValue(txtPrelimRec1Score, txtPrelimRec1Total),
                    GetValue(txtPrelimRec2Score, txtPrelimRec2Total)
                };

                double prelimClass = Average(prelimClassPerf);

                double[] prelimLab =
                {
                    GetValue(txtPrelimLab1Score, txtPrelimLab1Total),
                    GetValue(txtPrelimLab2Score, txtPrelimLab2Total),
                    GetValue(txtPrelimLab3Score, txtPrelimLab3Total),
                    GetValue(txtPrelimLab4Score, txtPrelimLab4Total)
                };

                double prelimLabAvg = Average(prelimLab);

                double[] prelimQuiz =
                {
                    GetValue(txtPrelimQuiz1Score, txtPrelimQuiz1Total),
                    GetValue(txtPrelimQuiz2Score, txtPrelimQuiz2Total),
                    GetValue(txtPrelimQuiz3Score, txtPrelimQuiz3Total)
                };

                double prelimQuizAvg = Average(prelimQuiz);

                double[] prelimLabExam =
                {
                    GetValue(txtPrelimLabExam1Score, txtPrelimLabExam1Total),
                    GetValue(txtPrelimLabExam2Score, txtPrelimLabExam2Total)
                };

                double prelimLabExamAvg = Average(prelimLabExam);

                double prelimWritten = GetValue(txtPrelimExamScore, txtPrelimMidExamTotal);

                double prelim =
                    (prelimClass * 0.10) +
                    (prelimLabAvg * 0.10) +
                    (prelimQuizAvg * 0.20) +
                    (prelimLabExamAvg * 0.20) +
                    (prelimWritten * 0.40);

                txtPrelimGrade.Text = prelim.ToString("F2");

               

                double midterm = prelim;

                txtMidtermGrade.Text = midterm.ToString("F2");

               

                double finalsClass = prelimClass;
                double finalsLab = prelimLabAvg;
                double finalsQuiz = prelimQuizAvg;

                double[] finalProject =
                {
                    GetValue(txtFinalsPresentationScore, txtFinalsPresentationTotal),
                    GetValue(txtFinalsManuscriptScore, txtFinalsManuscriptTotal)
                };

                double finalProjectAvg = Average(finalProject);

                double finalsWritten = GetValue(txtFinalsExamScore, txtFinalsExamTotal);

                double finals =
                    (finalsClass * 0.05) +
                    (finalsLab * 0.10) +
                    (finalsQuiz * 0.20) +
                    (finalProjectAvg * 0.25) +
                    (finalsWritten * 0.40);

                txtFinals.Text = finals.ToString("F2");

              

                double finalGrade =
                    (prelim * 0.33) +
                    (midterm * 0.33) +
                    (finals * 0.33);

                txtFinalGrade.Text = finalGrade.ToString("F2");
            }
            catch
            {
                
            }
        }

       
        private double Average(double[] values)
        {
            double sum = 0;

            for (int i = 0; i < values.Length; i++)
            {
                sum += values[i];
            }

            return sum / values.Length;
        }

       
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearTextBoxes(this);
        }

        private void ClearTextBoxes(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox)
                {
                    c.Text = "";
                }
                else
                {
                    ClearTextBoxes(c);
                }
            }
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

    }
}

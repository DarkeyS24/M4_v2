using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using M4_v2.Context;
using M4_v2.Models;

namespace M4_v2
{
    public partial class Form1 : Form
    {
        private int year = DateTime.Now.Year;
        private Login form;
        private readonly Sessao4 context;
        private List<Cidade> cidades = new List<Cidade>();
        private List<Estado> estados = new List<Estado>();
        private List<TiposAtendimento> tiposAtendimento = new List<TiposAtendimento>();

        public Form1()
        {
            InitializeComponent();
            context = Sessao4.GetInstance();
            SetComboBoxes();
            SetDGV();
            SetTransportsPieChart();
        }

        public void SetComboBoxes()
        {
            cidades = context.Cidade.ToList();
            estados = context.Estado.ToList();
            tiposAtendimento = context.TiposAtendimento.ToList();

            tipoAtendimetoCb.DataSource = new List<string>(tiposAtendimento.Select(ta => ta.TipoAtendimento).ToList());
            tipoAtendimetoCb.SelectedIndex = 0;

            origemCb.DataSource = new List<string>(cidades.Select(c => c.Cidade1).ToList());
            origemCb.SelectedIndex = 0;

            destinoCb.DataSource = new List<string>(cidades.Select(c => c.Cidade1).ToList());
            destinoCb.SelectedIndex = 0;

            diasCb.DataSource = new List<string>() { "Selecione","7 dias","15 dias","30 dias","60 dias"};
            diasCb.SelectedIndex = 0;

            transporteCb.DataSource = new List<string>() { "Selecione","Ambulância", "UTI Móvel", "Helicóptero"};
            transporteCb.SelectedIndex = 0;

            ChartAtendimentoCb.SelectedIndex = 0;
            chartStatusCb.SelectedIndex = 0;
        }

        public void SetTransportsPieChart()
        {
            var atendimentos = context.TransferenciasPaciente.ToList();
            pieChart.Legends.Clear();
            pieChart.ChartAreas.Clear();
            pieChart.Series.Clear();

            Series series = new Series() { ChartType = SeriesChartType.Pie};
            series.Points.AddXY("Ambulâncias", atendimentos.Count(a => a.TipoTransporte == "Ambulâncias"));
            series.Points.AddXY("UTI Móvel", atendimentos.Count(a => a.TipoTransporte == "UTI Móvel"));
            series.Points.AddXY("Helicóptero", atendimentos.Count(a => a.TipoTransporte == "Helicóptero"));

            pieChart.ChartAreas.Add(new ChartArea());
            pieChart.Series.Add(series);

            valueLbl.Text = atendimentos.Sum(a => a.ValorTotalPago).ToString();
            qtdTranferenciasLbl.Text = atendimentos.Count().ToString();
        }

        public void SetAtendimetosChart()
        {
            var atendimentos = context.Atendimento.ToList();
            chartAtendimento.Legends.Clear();
            chartAtendimento.ChartAreas.Clear();
            chartAtendimento.Series.Clear();

            Series series = new Series() { ChartType = ChartAtendimentoCb.SelectedIndex ==  0 ? SeriesChartType.Line : ChartAtendimentoCb.SelectedIndex == 1 ? SeriesChartType.Bar : SeriesChartType.Column };
            series.Points.AddXY("Consulta", atendimentos.Count(a => a.TipoAtendimentoId == 1));
            series.Points.AddXY("Cirurgia", atendimentos.Count(a => a.TipoAtendimentoId == 2));
            series.Points.AddXY("Internação", atendimentos.Count(a => a.TipoAtendimentoId == 3));
            series.Points.AddXY("UTI", atendimentos.Count(a => a.TipoAtendimentoId == 4));

            chartAtendimento.ChartAreas.Add(new ChartArea());
            chartAtendimento.Series.Add(series);
        }

        public void SetStatusChart()
        {
            var atendimentos = context.Atendimento.ToList();
            chartStatus.Legends.Clear();
            chartStatus.ChartAreas.Clear();
            chartStatus.Series.Clear();

            Series series = new Series() { ChartType = chartStatusCb.SelectedIndex ==  0 ? SeriesChartType.Line : ChartAtendimentoCb.SelectedIndex == 1 ? SeriesChartType.Bar : SeriesChartType.Column };
            series.Points.AddXY("Aguardando atendimento", atendimentos.Count(a => a.StatusClinicoId == 1));
            series.Points.AddXY("Em tratamento", atendimentos.Count(a => a.StatusClinicoId == 2));
            series.Points.AddXY("Alta", atendimentos.Count(a => a.StatusClinicoId == 3));
            series.Points.AddXY("Óbito", atendimentos.Count(a => a.StatusClinicoId == 4));

            chartStatus.ChartAreas.Add(new ChartArea());
            chartStatus.Series.Add(series);
        }

        public void SetPrevForm(Login form)
        {
            this.form = form;   
        }

        public void SetDGV()
        {
            var atendimentos = context.TransferenciasPaciente.ToList();
            if (atendimentos.Count > 0)
            {
                janeiroColum.HeaderText = $"01/{year}";
                FevereiroColumn.HeaderText = $"02/{year}";
                MarcoColumn.HeaderText = $"03/{year}";
                AbrilColumn.HeaderText = $"04/{year}";
                MaioColumn.HeaderText = $"05/{year}";
                JunhoColumn.HeaderText = $"06/{year}";
                JulhoColumn.HeaderText = $"07/{year}";
                AgostoColumn.HeaderText = $"08/{year}";
                SetembroColumn.HeaderText = $"09/{year}";
                OutubroColumn.HeaderText = $"10/{year}";
                NovembroColumn.HeaderText = $"11/{year}";
                DezembroColumn.HeaderText = $"12/{year}";


                var enero = atendimentos.Where(a => a.TipoTransporte == "Ambulância" && a.DataTransferencia.Value.Date.Month ==  1 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                var febrero = atendimentos.Where(a => a.TipoTransporte == "Ambulância" && a.DataTransferencia.Value.Date.Month == 2 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                var marzo = atendimentos.Where(a => a.TipoTransporte == "Ambulância" && a.DataTransferencia.Value.Date.Month == 3 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                var abril = atendimentos.Where(a => a.TipoTransporte == "Ambulância" && a.DataTransferencia.Value.Date.Month == 4 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                var mayo = atendimentos.Where(a => a.TipoTransporte == "Ambulância" && a.DataTransferencia.Value.Date.Month == 5 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                var junio = atendimentos.Where(a => a.TipoTransporte == "Ambulância" && a.DataTransferencia.Value.Date.Month == 6 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                var julio = atendimentos.Where(a => a.TipoTransporte == "Ambulância" && a.DataTransferencia.Value.Date.Month == 7 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                var agosto = atendimentos.Where(a => a.TipoTransporte == "Ambulância" && a.DataTransferencia.Value.Date.Month == 8 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                var septiembre = atendimentos.Where(a => a.TipoTransporte == "Ambulância" && a.DataTransferencia.Value.Date.Month == 9 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                var octrubre = atendimentos.Where(a => a.TipoTransporte == "Ambulância" && a.DataTransferencia.Value.Date.Month == 10 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                var noviembre = atendimentos.Where(a => a.TipoTransporte == "Ambulância" && a.DataTransferencia.Value.Date.Month == 11 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                var diciembre = atendimentos.Where(a => a.TipoTransporte == "Ambulância" && a.DataTransferencia.Value.Date.Month == 12 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);

                dgvSolicitacoes.Rows.Add("Ambulância", enero, febrero,marzo,abril,mayo,junio,julio,agosto,septiembre,octrubre,noviembre,diciembre);

                 enero = atendimentos.Where(a => a.TipoTransporte == "UTI Móvel" && a.DataTransferencia.Value.Date.Month == 1 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                 febrero = atendimentos.Where(a => a.TipoTransporte == "UTI Móvel" && a.DataTransferencia.Value.Date.Month == 2 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                 marzo = atendimentos.Where(a => a.TipoTransporte == "UTI Móvel" && a.DataTransferencia.Value.Date.Month == 3 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                 abril = atendimentos.Where(a => a.TipoTransporte == "UTI Móvel" && a.DataTransferencia.Value.Date.Month == 4 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                 mayo = atendimentos.Where(a => a.TipoTransporte == "UTI Móvel" && a.DataTransferencia.Value.Date.Month == 5 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                 junio = atendimentos.Where(a => a.TipoTransporte == "UTI Móvel" && a.DataTransferencia.Value.Date.Month == 6 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                 julio = atendimentos.Where(a => a.TipoTransporte == "UTI Móvel" && a.DataTransferencia.Value.Date.Month == 7 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                 agosto = atendimentos.Where(a => a.TipoTransporte == "UTI Móvel" && a.DataTransferencia.Value.Date.Month == 8 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                 septiembre = atendimentos.Where(a => a.TipoTransporte == "UTI Móvel" && a.DataTransferencia.Value.Date.Month == 9 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                 octrubre = atendimentos.Where(a => a.TipoTransporte == "UTI Móvel" && a.DataTransferencia.Value.Date.Month == 10 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                 noviembre = atendimentos.Where(a => a.TipoTransporte == "UTI Móvel" && a.DataTransferencia.Value.Date.Month == 11 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                 diciembre = atendimentos.Where(a => a.TipoTransporte == "UTI Móvel" && a.DataTransferencia.Value.Date.Month == 12 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);

                dgvSolicitacoes.Rows.Add("UTI Móvel", enero, febrero, marzo, abril, mayo, junio, julio, agosto, septiembre, octrubre, noviembre, diciembre);

                enero = atendimentos.Where(a => a.TipoTransporte == "Helicóptero" && a.DataTransferencia.Value.Date.Month == 1 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                febrero = atendimentos.Where(a => a.TipoTransporte == "Helicóptero" && a.DataTransferencia.Value.Date.Month == 2 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                marzo = atendimentos.Where(a => a.TipoTransporte == "Helicóptero" && a.DataTransferencia.Value.Date.Month == 3 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                abril = atendimentos.Where(a => a.TipoTransporte == "Helicóptero" && a.DataTransferencia.Value.Date.Month == 4 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                mayo = atendimentos.Where(a => a.TipoTransporte == "Helicóptero" && a.DataTransferencia.Value.Date.Month == 5 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                junio = atendimentos.Where(a => a.TipoTransporte == "Helicóptero" && a.DataTransferencia.Value.Date.Month == 6 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                julio = atendimentos.Where(a => a.TipoTransporte == "Helicóptero" && a.DataTransferencia.Value.Date.Month == 7 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                agosto = atendimentos.Where(a => a.TipoTransporte == "Helicóptero" && a.DataTransferencia.Value.Date.Month == 8 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                septiembre = atendimentos.Where(a => a.TipoTransporte == "Helicóptero" && a.DataTransferencia.Value.Date.Month == 9 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                octrubre = atendimentos.Where(a => a.TipoTransporte == "Helicóptero" && a.DataTransferencia.Value.Date.Month == 10 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                noviembre = atendimentos.Where(a => a.TipoTransporte == "Helicóptero" && a.DataTransferencia.Value.Date.Month == 11 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);
                diciembre = atendimentos.Where(a => a.TipoTransporte == "Helicóptero" && a.DataTransferencia.Value.Date.Month == 12 && a.DataTransferencia.Value.Date.Year == year).Sum(a => a.ValorTotalPago);

                dgvSolicitacoes.Rows.Add("Helicóptero", enero, febrero, marzo, abril, mayo, junio, julio, agosto, septiembre, octrubre, noviembre, diciembre);
            }
        }

        private void nextYearBtn_Click(object sender, EventArgs e)
        {
            year++;
            SetDGV();
        }

        private void prevYearBtn_Click(object sender, EventArgs e)
        {
            year--;
            SetDGV();
        }

        private void chartStatusCb_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetStatusChart();
        }

        private void ChartAtendimentoCb_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetAtendimetosChart();
        }
    }
}

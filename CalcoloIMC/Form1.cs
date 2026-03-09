namespace CalcoloIMC
{
    public partial class Form1 : Form
    {
        struct Persona
        {
            public string nome;
            public int peso;
            public int altezza;
            public double imc;
            public string categoriaIMC;

            // Costruttore: inizializza tutti i campi
            public Persona(string n, int p, int a, double indice)
            {
                nome = n;
                peso = p;
                altezza = a;
                imc = indice;
                if (imc < 18.5)
                {
                    categoriaIMC = "Sottopeso";
                }
                else if (imc < 25)
                {
                    categoriaIMC = "Normopeso";
                }
                else if (imc < 30)
                {
                    categoriaIMC = "Sovrappeso";
                }
                else
                {
                    categoriaIMC = "Obeso";
                }
            }

            // Metodo che restituisce una stringa formattata per la ListBox
            public string Stampa()
            {
                return $"Nome: {nome}  |  Peso: {peso} kg  |  Altezza: {altezza} cm |  IMC: {imc} | Categoria: {categoriaIMC}";
            }
        }

        // Lista che contiene tutte le persone inserite
        private List<Persona> elencoPersone = new List<Persona>();

        public Form1()
        {
            InitializeComponent();
        }

        // Pulsante AGGIUNGI
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string nomeCognome = txtNome.Text;

            if (!int.TryParse(txtPeso.Text, out int Peso) || Peso < 1 || Peso > 350)
            {
                MessageBox.Show("Peso non valido");
                return;
            }
            if (!int.TryParse(txtAltezza.Text, out int Altezza) || Altezza < 50 || Altezza > 250)
            {
                MessageBox.Show("Altezza non valida");
                return;
            }

            int altezzaCm = Altezza;
            double altezzaM = altezzaCm / 100.0;
            double IMC = Peso / (altezzaM * altezzaM);
            IMC = Math.Round(IMC, 2);

            Persona nuovaPersona = new Persona(nomeCognome, Peso, altezzaCm, IMC);
            elencoPersone.Add(nuovaPersona);
            lstPersone.Items.Add(nuovaPersona.Stampa());
        }

        // Pulsante ESEGUI: decide quale calcolo fare
        private void btnEsegui_Click(object sender, EventArgs e)
        {
            if (elencoPersone.Count == 0)
            {
                MessageBox.Show("Nessuna persona inserita");
                return;
            }
            // Controllo quale RadioButton è selezionato

            if (rdbMedia.Checked)
            {
                CalcolaMediaIMC();
            }
            else if (rdbMediana.Checked)
            {
                CalcolaMedianaIMC();
            }
            else if (rdbModa.Checked)
            {
                CalcolaModaIMC();
            }
            else if (rdbVarianza.Checked)
            {
                CalcolaVarianzaIMC();
            }
        }

        // Permette solo numeri nel campo peso
        private void txtPeso_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Permette solo numeri nel campo altezza
        private void txtAltezza_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Calcola la media degli IMC
        private void CalcolaMediaIMC()
        {
            double somma = 0;
            foreach (var persona in elencoPersone)
            {
                somma += persona.imc;
            }
            double media = somma / elencoPersone.Count;
            media = Math.Round(media, 2);

            txtRisposta.Text = $"Media IMC: {media}";
        }

        // Calcola la moda (categoria più frequente)
        private void CalcolaModaIMC()
        {
            double moda = elencoPersone[0].imc;
            int maxCount = 1;

            for (int i = 0; i < elencoPersone.Count; i++)
            {
                int count = 1;
                for (int j = i + 1; j < elencoPersone.Count; j++)
                {
                    if (elencoPersone[j].imc == elencoPersone[i].imc)
                        count++;
                }
                if (count > maxCount)
                {
                    maxCount = count;
                    moda = elencoPersone[i].imc;
                }
            }

            txtRisposta.Text = $"Moda IMC: {moda} (frequenza: {maxCount})";
        }

        // Calcola la mediana degli IMC
        private void CalcolaMedianaIMC()
        {
            List<double> imcList = new List<double>();
            foreach (var persona in elencoPersone)
            {
                imcList.Add(persona.imc);
            }
            imcList.Sort();

            double mediana;
            int n = imcList.Count;
            if (n % 2 == 1)
            {
                mediana = imcList[n / 2];
            }
            else
            {
                mediana = (imcList[(n / 2) - 1] + imcList[n / 2]) / 2.0;
            }

            txtRisposta.Text = $"Mediana IMC: {mediana}";
        }

        // Calcola la varianza degli IMC
        private void CalcolaVarianzaIMC()
        {
            double somma = 0;
            foreach (var persona in elencoPersone)
            {
                somma += persona.imc;
            }
            double media = somma / elencoPersone.Count;

            double sommaScarti = 0;
            foreach (var persona in elencoPersone)
            {
                sommaScarti += Math.Pow(persona.imc - media, 2);
            }
            double varianza = sommaScarti / elencoPersone.Count;
            varianza = Math.Round(varianza, 2);

            txtRisposta.Text = $"Varianza IMC: {varianza}";
        }

        //Salva la list in un file di testo
        private void btnSalva_Click(object sender, EventArgs e)
        {
            if (elencoPersone.Count == 0)
            {
                txtRisposta.Text = "Non ci sono persone";
                return;
            }

            using (StreamWriter writer = new StreamWriter("File IMC.txt", false))
            {
                foreach (var pers in elencoPersone)
                {
                    writer.WriteLine(pers.Stampa());
                }
            }
            txtRisposta.Text = "File salvato correttamente!";

        }
    }
}
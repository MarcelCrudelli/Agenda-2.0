using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.IO; // Necessário para salvar e carregar arquivos

// ----------------------------------------------------------------------------
// CLASSE DATA: Representa uma data de forma simples. (MODELO)
// ----------------------------------------------------------------------------
public class Data
{
    public int Dia { get; set; }
    public int Mes { get; set; }
    public int Ano { get; set; }

    public Data(int dia, int mes, int ano)
    {
        setData(dia, mes, ano);
    }

    public Data()
    {
        setData(1, 1, 1900);
    }

    public void setData(int dia, int mes, int ano)
    {
        this.Dia = dia;
        this.Mes = mes;
        this.Ano = ano;
    }

    public override string ToString()
    {
        // Formato dd/mm/aaaa
        return $"{Dia:D2}/{Mes:D2}/{Ano}";
    }
}

// ----------------------------------------------------------------------------
// CLASSE TELEFONE: Armazena os dados de um telefone. (MODELO)
// ----------------------------------------------------------------------------
public class Telefone
{
    public string Tipo { get; set; }
    public string Numero { get; set; }
    public bool Principal { get; set; }

    public Telefone(string tipo, string numero, bool principal)
    {
        this.Tipo = tipo;
        this.Numero = numero;
        this.Principal = principal;
    }
}

// ----------------------------------------------------------------------------
// CLASSE CONTATO: O objeto principal da nossa agenda. (MODELO)
// ----------------------------------------------------------------------------
public class Contato
{
    public string Email { get; set; }
    public string Nome { get; set; }
    public Data DtNasc { get; set; }

    public List<Telefone> Telefones { get; private set; }

    public Contato(string email, string nome, Data dtNasc)
    {
        this.Email = email;
        this.Nome = nome;
        this.DtNasc = dtNasc;
        this.Telefones = new List<Telefone>();
    }

    public Contato(string email)
    {
        this.Email = email;
        this.Telefones = new List<Telefone>();
    }

    public int getIdade()
    {
        int idade = DateTime.Now.Year - DtNasc.Ano;

        if (DateTime.Now.DayOfYear < new DateTime(DateTime.Now.Year, DtNasc.Mes, DtNasc.Dia).DayOfYear)
        {
            idade--;
        }
        return idade;
    }

    public void adicionarTelefone(Telefone t)
    {
        this.Telefones.Add(t);
    }

    public string getTelefonePrincipal()
    {
        Telefone telPrincipal = this.Telefones.FirstOrDefault(t => t.Principal == true);

        if (telPrincipal != null)
        {
            return $"{telPrincipal.Tipo}: {telPrincipal.Numero}";
        }
        return "Nenhum telefone principal.";
    }

    public override bool Equals(object obj)
    {
        if (!(obj is Contato))
        {
            return false;
        }
        Contato outro = (Contato)obj;
        return this.Email.Equals(outro.Email, StringComparison.OrdinalIgnoreCase);
    }

    // Usado pela ListBox para exibir o resumo
    public override string ToString()
    {
        return $"Nome: {this.Nome} - Email: {this.Email}";
    }

    // Usado para exibir os detalhes e salvar no arquivo
    public string DetalhesToString()
    {
        return $"Nome: {this.Nome}\n" +
               $"Email: {this.Email}\n" +
               $"Nascimento: {this.DtNasc.ToString()}\n" +
               $"Idade: {this.getIdade()} anos\n" +
               $"Telefone Principal: {this.getTelefonePrincipal()}";
    }
}

// ----------------------------------------------------------------------------
// CLASSE CONTATOS: É a nossa "Agenda". (MODELO)
// ----------------------------------------------------------------------------
public class Contatos
{
    private List<Contato> agenda;

    public List<Contato> Agenda
    {
        get { return agenda; }
    }

    public Contatos()
    {
        this.agenda = new List<Contato>();
    }

    public bool adicionar(Contato c)
    {
        if (pesquisar(c) != null)
        {
            return false;
        }
        this.agenda.Add(c);
        return true;
    }

    public Contato pesquisar(Contato c)
    {
        return this.agenda.FirstOrDefault(contatoNaLista => contatoNaLista.Equals(c));
    }

    public bool alterar(Contato c)
    {
        int index = this.agenda.FindIndex(contato => contato.Equals(c));
        return index != -1;
    }

    public bool remover(Contato c)
    {
        return this.agenda.Remove(c);
    }
}

// ----------------------------------------------------------------------------
// CLASSE FORM1: O Controlador (Lógica de botões) e Visão (Interface)
// ----------------------------------------------------------------------------
public partial class Form1 : Form
{
    // A nossa agenda, declarada para ser única
    private Contatos minhaAgenda = new Contatos();

    // Nota: O Visual Studio irá gerar o método InitializeComponent()
    public Form1()
    {
        // Use o nome do seu formulário aqui.
        // InitializeComponent();
        
        // Exemplo de como inicializar a ListBox no construtor
        if (this.Controls.Find("lstContatos", true).FirstOrDefault() is ListBox lst)
        {
            lst.SelectedIndexChanged += lstContatos_SelectedIndexChanged;
        }
        
        // Carrega dados iniciais para testar
        CarregarDadosIniciais();
    }

    private void CarregarDadosIniciais()
    {
        // Contato de exemplo 1
        Contato c1 = new Contato("alice@mail.com", "Alice Silva", new Data(15, 5, 1990));
        c1.adicionarTelefone(new Telefone("Celular", "11 98888-7777", true));
        minhaAgenda.adicionar(c1);

        // Contato de exemplo 2
        Contato c2 = new Contato("bob@mail.com", "Bob Souza", new Data(10, 11, 2000));
        c2.adicionarTelefone(new Telefone("Casa", "13 3444-5555", true));
        minhaAgenda.adicionar(c2);

        AtualizarListaContatos();
    }

    // -------------------------------------------------------------------
    // Métodos Auxiliares
    // -------------------------------------------------------------------

    private TextBox EncontrarTextBox(string nome) => (TextBox)this.Controls.Find(nome, true).FirstOrDefault();
    private ListBox EncontrarListBox(string nome) => (ListBox)this.Controls.Find(nome, true).FirstOrDefault();

    private void AtualizarListaContatos()
    {
        ListBox lst = EncontrarListBox("lstContatos");
        if (lst == null) return;

        lst.Items.Clear();
        foreach (Contato c in minhaAgenda.Agenda)
        {
            lst.Items.Add(c);
        }
    }

    private string FormatarDadosParaArquivo()
    {
        string dadosArquivo = "--- AGENDA DE CONTATOS ---\n\n";

        if (minhaAgenda.Agenda.Count == 0)
        {
            dadosArquivo += "A agenda está vazia.";
            return dadosArquivo;
        }

        foreach (Contato c in minhaAgenda.Agenda)
        {
            dadosArquivo += c.DetalhesToString() + "\n";
            dadosArquivo += "-----------------------------\n";
        }

        return dadosArquivo;
    }


    // -------------------------------------------------------------------
    // Ação do Botão ADICIONAR (btnAdicionar)
    // -------------------------------------------------------------------
    private void btnAdicionar_Click(object sender, EventArgs e)
    {
        try
        {
            // Busca dos componentes
            TextBox txtNome = EncontrarTextBox("txtNome");
            TextBox txtEmail = EncontrarTextBox("txtEmail");
            TextBox txtDia = EncontrarTextBox("txtDia");
            TextBox txtMes = EncontrarTextBox("txtMes");
            TextBox txtAno = EncontrarTextBox("txtAno");
            TextBox txtTipoTel = EncontrarTextBox("txtTipoTel");
            TextBox txtNumTel = EncontrarTextBox("txtNumTel");

            if (txtNome == null || txtEmail == null || txtDia == null || txtNumTel == null) return; 

            // Validação de campos e criação de objetos
            int dia = int.Parse(txtDia.Text);
            int mes = int.Parse(txtMes.Text);
            int ano = int.Parse(txtAno.Text);

            Data dtNasc = new Data(dia, mes, ano);
            Contato novoContato = new Contato(txtEmail.Text, txtNome.Text, dtNasc);

            // Adicionar Telefone
            if (!string.IsNullOrWhiteSpace(txtNumTel.Text))
            {
                novoContato.adicionarTelefone(new Telefone(txtTipoTel.Text, txtNumTel.Text, true));
            }

            // Adicionar na Agenda (Modelo)
            if (minhaAgenda.adicionar(novoContato))
            {
                MessageBox.Show("Contato adicionado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AtualizarListaContatos();
            }
            else
            {
                MessageBox.Show("ERRO: Já existe um contato com este Email.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Limpar campos
            txtNome.Clear(); txtEmail.Clear(); txtDia.Clear(); txtMes.Clear();
            txtAno.Clear(); txtTipoTel.Clear(); txtNumTel.Clear();
        }
        catch (FormatException)
        {
            MessageBox.Show("Erro de formato. Verifique se Dia, Mês e Ano são números válidos.", "Erro de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ocorreu um erro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // -------------------------------------------------------------------
    // Ação do Botão PESQUISAR (btnPesquisar)
    // -------------------------------------------------------------------
    private void btnPesquisar_Click(object sender, EventArgs e)
    {
        TextBox txtEmail = EncontrarTextBox("txtEmail");
        if (txtEmail == null) return; 

        string emailBusca = txtEmail.Text;
        if (string.IsNullOrWhiteSpace(emailBusca))
        {
            MessageBox.Show("Preencha o campo Email para pesquisar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Contato contatoEncontrado = minhaAgenda.pesquisar(new Contato(emailBusca));

        if (contatoEncontrado != null)
        {
            MessageBox.Show(contatoEncontrado.DetalhesToString(), "Contato Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            // Tenta selecionar na lista
            ListBox lst = EncontrarListBox("lstContatos");
            if (lst != null) lst.SelectedItem = contatoEncontrado;
        }
        else
        {
            MessageBox.Show("Contato não encontrado na agenda.", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }
    }

    // -------------------------------------------------------------------
    // Ação do Botão REMOVER (btnRemover)
    // -------------------------------------------------------------------
    private void btnRemover_Click(object sender, EventArgs e)
    {
        TextBox txtEmail = EncontrarTextBox("txtEmail");
        if (txtEmail == null) return; 

        string emailRemover = txtEmail.Text;
        if (string.IsNullOrWhiteSpace(emailRemover))
        {
            MessageBox.Show("Preencha o campo Email para remover.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Contato criterio = new Contato(emailRemover);

        if (minhaAgenda.remover(criterio))
        {
            MessageBox.Show("Contato removido com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            AtualizarListaContatos(); // Atualiza a ListBox
        }
        else
        {
            MessageBox.Show("ERRO: Contato não encontrado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // -------------------------------------------------------------------
    // Ação do Botão LISTAR (btnListar)
    // -------------------------------------------------------------------
    private void btnListar_Click(object sender, EventArgs e)
    {
        AtualizarListaContatos();
        MessageBox.Show($"Agenda possui {minhaAgenda.Agenda.Count} contatos.", "Total", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
    
    // -------------------------------------------------------------------
    // Ação do Botão SALVAR (btnSalvar)
    // -------------------------------------------------------------------
    private void btnSalvar_Click(object sender, EventArgs e)
    {
        SaveFileDialog saveDialog = new SaveFileDialog();

        saveDialog.Filter = "Arquivos de Texto (*.txt)|*.txt|Todos os Arquivos (*.*)|*.*";
        saveDialog.Title = "Salvar Agenda como Arquivo de Texto";
        saveDialog.FileName = "minha_agenda.txt";

        if (saveDialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                string conteudo = FormatarDadosParaArquivo();
                // Usa System.IO.File para escrever
                File.WriteAllText(saveDialog.FileName, conteudo);

                MessageBox.Show("Dados salvos com sucesso!", "Salvo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar o arquivo: " + ex.Message, "Erro de Salvamento", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // -------------------------------------------------------------------
    // Ação ao CLICAR em um item da ListBox (lstContatos)
    // -------------------------------------------------------------------
    private void lstContatos_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (sender is ListBox lst && lst.SelectedItem is Contato contatoSelecionado)
        {
            // Exibe todos os detalhes do contato selecionado.
            MessageBox.Show(contatoSelecionado.DetalhesToString(), $"Detalhes de {contatoSelecionado.Nome}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
    
    // -------------------------------------------------------------------
    // O método AlterarContato() não está mapeado em um botão, mas pode ser
    // usado para alterar dados do contato, como o nome, se você implementar.
    // -------------------------------------------------------------------
}
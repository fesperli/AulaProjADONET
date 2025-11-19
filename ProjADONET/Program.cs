using Microsoft.Data.SqlClient;
using ProjADONET;

var connection = new SqlConnection(DBConnection.GetConnectionString());

#region Insert

var pessoa = new Pessoa("Virgulino", "2222", new DateOnly(2044, 5, 19));

 //var sqlInsertPessoa = $"INSERT INTO Pessoas (nome, cpf, dataNascimento) VALUES (@Nome, @Cpf, @DataNascimento);" +
                      //$"SELECT SCOPE_IDENTITY();";

connection.Open();

//var command = new SqlCommand(sqlInsertPessoa, connection);

//command.Parameters.AddWithValue("@Nome", pessoa.Nome);
//command.Parameters.AddWithValue("@Cpf", pessoa.Cpf);
//command.Parameters.AddWithValue("@DataNascimento", pessoa.DataNascimento);

//int pessoaid = Convert.ToInt32(command.ExecuteScalar());

//var telefone = new Telefone("31", "11112222", "Fixo", pessoaid);

//var sqlInsertTelefone = $"INSERT INTO Telefones (ddd, numero, tipo, pessoaId) VALUES (@Ddd, @Numero, @Tipo, @PessoaId)";

//command = new SqlCommand(sqlInsertTelefone, connection);
//command.Parameters.AddWithValue("@Ddd", telefone.Ddd);
//command.Parameters.AddWithValue("@Numero", telefone.Numero);
//command.Parameters.AddWithValue("@Tipo", telefone.Tipo);
//command.Parameters.AddWithValue("@PessoaId", telefone.PessoaId);

//command.ExecuteNonQuery();

//var endereco = new Endereco("Ponto", 2, "", "Ponto e Virgula", "Travessao", "RR", "696969", pessoaid);

//var sqlInsertEndereco = $"INSERT INTO Enderecos (logradouro, numero, complemento, bairro, cidade, estado, cep, pessoaId) " +
//                        $"VALUES (@Logradouro, @Numero, @Complemento, @Bairro, @Cidade, @Estado, @Cep, @PessoaId)";

//command = new SqlCommand(sqlInsertEndereco, connection);
//command.Parameters.AddWithValue("@Logradouro", endereco.Logradouro);
//command.Parameters.AddWithValue("@Numero", endereco.Numero);
//command.Parameters.AddWithValue("@Complemento", endereco.Complemento);
//command.Parameters.AddWithValue("@Bairro", endereco.Bairro);
//command.Parameters.AddWithValue("@Cidade", endereco.Cidade);
//command.Parameters.AddWithValue("@Estado", endereco.Estado);
//command.Parameters.AddWithValue("@Cep", endereco.Cep);
//command.Parameters.AddWithValue("@PessoaId", endereco.PessoaId);

//command.ExecuteNonQuery();

connection.Close();

#endregion

#region Select Pessoa
connection.Open();

//var sqlSelectPessoas = "SELECT id, nome, cpf, dataNascimento FROM Pessoas";
var sqlSelectPessoas = "SELECT p.id, p.nome, p.cpf, p.dataNascimento " +
                       "FROM Pessoas p";


var command = new SqlCommand(sqlSelectPessoas, connection);

var reader = command.ExecuteReader();

while (reader.Read())
{

    var pessoaLida = new Pessoa(
        reader.GetString(1),
        reader.GetString(2),
        DateOnly.FromDateTime(reader.GetDateTime(3))
    );
    pessoaLida.setId(reader.GetInt32(0));
}


connection.Close();
#endregion

#region Select Telefones
connection.Open();

var sqlSelectTelefones = "SELECT p.id, p.nome, p.cpf, p.dataNascimento, t.id, t.ddd, t.numero, t.tipo, t.pessoaId " +
                       "FROM Pessoas p " +
                       "JOIN Telefones t " +
                       "ON t.pessoaId = p.id";

command = new SqlCommand(sqlSelectTelefones, connection);

reader = command.ExecuteReader();
var pessoas = new List<Pessoa>();

while (reader.Read())
{
    int pessoaId = reader.GetInt32(0);

    Pessoa pessoaExiste = pessoas.Find(p => p.Id == pessoaId);

    Pessoa pessoalatual;

    if (pessoaExiste is null)
    {
        pessoaExiste = new Pessoa(
        reader.GetString(1),
        reader.GetString(2),
        DateOnly.FromDateTime(reader.GetDateTime(3))
    );

        pessoaExiste.setId(pessoaId);

        pessoas.Add(pessoaExiste);
    }
    if (!reader.IsDBNull(4))
    {

       
        var telefoneLido = new Telefone(
            reader.GetString(5),
            reader.GetString(6),
            reader.GetString(7),
            reader.GetInt32(8)
        );

    pessoaExiste.Telefones.Add(telefoneLido);
    }
}


reader.Close();
connection.Close();

//foreach (var pessoasTel in pessoas)
//{
//    Console.WriteLine("Telefones: ");
//    Console.WriteLine(pessoasTel);
//    Console.WriteLine("");
//}

#endregion

#region Select Endereços

connection.Open();

var sqlSelectEnderecos = "SELECT p.id, p.nome, p.cpf, " +
    "p.dataNascimento, e.id, e.logradouro, e.numero, e.complemento, e.bairro, " +
    "e.cidade, e.estado, e.cep, e.pessoaId " +
                       "FROM Pessoas p " +
                       "INNER JOIN Enderecos e " +
                       "ON e.pessoaId = p.id";

command = new SqlCommand(sqlSelectEnderecos, connection);

reader = command.ExecuteReader();

while (reader.Read())
{
    int pessoaId = reader.GetInt32(0);

    Pessoa pessoaExiste = pessoas.Find(p => p.Id == pessoaId);

    

    if (pessoaExiste is null)
    {
        pessoaExiste = new Pessoa(
        reader.GetString(1),
        reader.GetString(2),
        DateOnly.FromDateTime(reader.GetDateTime(3))
        );

        pessoaExiste.setId(pessoaId);

        pessoas.Add(pessoaExiste);
    }
    if (!reader.IsDBNull(4))
    {
        var enderecoLido = new Endereco(

            reader.GetString(5),
            reader.GetInt32(6),
            reader.IsDBNull(7) ? "" : reader.GetString(7),
            reader.GetString(8),
            reader.GetString(9),
            reader.GetString(10),
            reader.GetString(11),
            reader.GetInt32(12)
            );
        enderecoLido.setIdEnd(reader.GetInt32(4));

        pessoaExiste.Enderecos.Add(enderecoLido);
    }
}
    reader.Close();
    connection.Close();
foreach (var pessoaEnd in pessoas)
{
    Console.WriteLine(pessoaEnd);
    Console.WriteLine("------------------");

}

#endregion

#region Update

connection.Open();

var sqlUpdatePessoa = "UPDATE Pessoas SET nome = @Nome WHERE id = @Id";

command = new SqlCommand(sqlUpdatePessoa, connection);
command.Parameters.AddWithValue("@Nome", "Felipe Dragon");
command.Parameters.AddWithValue("@Id", 2);

//command.ExecuteNonQuery();
connection.Close();

#endregion

#region Delete

connection.Open();

var sqlDeletePessoa = "DELETE FROM Pessoas WHERE id = @Id";

command = new SqlCommand(sqlDeletePessoa, connection);
command.Parameters.AddWithValue("@Id", 5);
//command.ExecuteNonQuery();

connection.Close();
#endregion
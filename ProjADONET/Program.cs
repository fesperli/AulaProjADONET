// See https://aka.ms/new-console-template for more information
using Microsoft.Data.SqlClient;
using ProjADONET;

Console.WriteLine("Hello, World!");

var connection = new SqlConnection(DBConnection.GetConnectionString());

#region Insert

var pessoa = new Pessoa("Yasuo", "123456789", new DateOnly(2010, 7, 07));

var sqlInsertPessoa = $"INSERT INTO Pessoas (nome, cpf, dataNascimento) VALUES (@Nome, @Cpf, @DataNascimento);" +
                       $"SELECT SCOPE_IDENTITY();";

connection.Open();

var command = new SqlCommand(sqlInsertPessoa, connection);

command.Parameters.AddWithValue("@Nome", pessoa.Nome);
command.Parameters.AddWithValue("@Cpf", pessoa.Cpf);
command.Parameters.AddWithValue("@DataNascimento", pessoa.DataNascimento);

int pessoaId = Convert.ToInt32(command.ExecuteScalar());

var telefone = new Telefone("16", "123456789", "Celular", pessoaId);

var sqlInsertTelefone = $"INSERT INTO Telefones (ddd, numero, tipo, pessoaId) VALUES (@Ddd, @Numero, @Tipo, @PessoaId)";

command = new SqlCommand(sqlInsertTelefone, connection);
command.Parameters.AddWithValue("@Ddd", telefone.Ddd);
command.Parameters.AddWithValue("@Numero", telefone.Numero);
command.Parameters.AddWithValue("@Tipo", telefone.Tipo);
command.Parameters.AddWithValue("@PessoaId", telefone.PessoaId);

command.ExecuteNonQuery();

connection.Close();

#endregion

#region Select
connection.Open();

//var sqlSelectPessoas = "SELECT id, nome, cpf, dataNascimento FROM Pessoas";
var sqlSelectPessoas =
   "SELECT p.id, p.nome, p.cpf, p.dataNascimento, " +
    "t.id AS telefoneId, t.ddd, t.numero, t.tipo, t.pessoaId " +
    "FROM Pessoas p " +
    "LEFT JOIN Telefones t ON p.id = t.pessoaId " +
    "ORDER BY p.id;";

command = new SqlCommand(sqlSelectPessoas, connection);

var reader = command.ExecuteReader();

while (reader.Read())
{
    var pessoaLida = new Pessoa(
        reader.GetString(1),
        reader.GetString(2),
        DateOnly.FromDateTime(reader.GetDateTime(3))
    );
    pessoaLida.setId(reader.GetInt32(0));
    
    var telefoneLido = new Telefone(
        reader.GetString(4),
        reader.GetString(5),
        reader.GetString(6),
        (reader.GetInt32(7))
        );
    
    pessoaLida.Telefones.Add(telefone);
    Console.WriteLine(pessoaLida);
    Console.WriteLine(telefone);
}

connection.Close();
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
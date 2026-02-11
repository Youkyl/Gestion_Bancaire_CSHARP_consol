
namespace Gestion_Bancaire.Repository;

using Npgsql;


using Gestion_Bancaire.Config;
using Gestion_Bancaire.Models;

public class ComptesRepository
{
    
    private readonly string _db;

    public function ComptesRepository()
    {
        _db = Database::getConnection();
    }

    public async Task<Comptes> InsertCompte(Comptes compte) 
    {

        using var connection = new NpgsqlConnection(_db);
        await connection.OpenAsync();

        const string query  = @"
            INSERT INTO compte (numero_compte, type, solde, duree_blocage)
            VALUES (@Num, @Type::type_compte, @Solde, @Duree)
            RETURNING id, date_creation;
        ";

       using var cmd = new NpgsqlCommand(query, connection);   

       
        cmd.Parameters.AddWithValue("@Num", compte.Nom);
        cmd.Parameters.AddWithValue("@Type", compte.Type);
        cmd.Parameters.AddWithValue("@Solde", compte.Solde);
        cmd.Parameters.AddWithValue("@Duree", compte.DureeDeblocage);

        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            compte.Id = reader.GetGuid(0).ToString();
            
            compte.DateCreation = reader.GetDateTime(1); 
        }

        return compte;
     

 
        
    }


    
    public async Task<Comptes> SelectAll()
    {
        var list = new List<Comptes>();

        using var connection = new NpgsqlConnection(_db);
        await connection.OpenAsync();

        string query = "SELECT * FROM compte";

        using var cmd = new NpgsqlCommand(query, connection);
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync()) 
        {
            comptes.Add(new Comptes
            {
                Id = reader.GetGuid32(reader.GetOrdinal("id")).ToString(),
                Num = reader.GetString(reader.GetOrdinal("numero_compte")),
                Solde = reader.GetDecimal(reader.GetOrdinal("solde")),
                Type = TypeDeCompte.FromDatabase(reader.GetString(reader.GetOrdinal("type"))),
                DureeDeblocage = reader.GetInt32(reader.GetOrdinal("duree_blocage")),
                DateCreation = reader.GetDateTime(reader.GetOrdinal("date_creation"))
            }
            );
        }

        return list;
    }


    public async Task<Comptes> selectAccByNum(string numeroCompte) {

        using var connection = new NpgsqlConnection(_db);
        await connection.OpenAsync();
    
        string query = @"SELECT * FROM compte WHERE numero_compte = @Num";

        using var cmd = new NpgsqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@Num", numeroCompte);

        using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync()) 
            return null;
        
        return new Comptes
        {
                Id = reader.GetGuid32(reader.GetOrdinal("id")).ToString(),
                Num = reader.GetString(reader.GetOrdinal("numero_compte")),
                Solde = reader.GetDecimal(reader.GetOrdinal("solde")),
                Type = TypeDeCompte.FromDatabase(reader.GetString(reader.GetOrdinal("type"))),
                DureeDeblocage = reader.GetInt32(reader.GetOrdinal("duree_blocage")),
                DateCreation = reader.GetDateTime(reader.GetOrdinal("date_creation"))   
        };

    }
    


    public async Task<Comptes> UpdateSoldeAcc( string numeroDeCompte, decimal newSolde) 
    {
        using var connection = new NpgsqlConnection(_db);
        await connection.OpenAsync();

        string query  = @"
            UPDATE compte
            SET solde = @Solde
            WHERE numero_compte = @Num
        ";

        using var cmd = new NpgsqlCommand(query, connection);  

        cmd.Parameters.AddWithValue("@Solde", newSolde);
        cmd.Parameters.AddWithValue("@Num", numeroDeCompte);

        await cmd.ExecuteNonQueryAsync();
    }

}


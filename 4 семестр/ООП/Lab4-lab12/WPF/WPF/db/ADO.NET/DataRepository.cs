using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WPF.Models;

namespace WPF.db.ADO.NET
{
    public class DataRepository
    {
        private readonly string _connectionString = DatabaseHelper.ConnectionString;

        public void AddConsultationRequest(ConsultationRequest req)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand(@"
            INSERT INTO ConsultationRequests
            (ClientName, Email, RequestDate, IsProcessed, Notes, UserId, AdminResponse)
            VALUES (@ClientName, @Email, @RequestDate, @IsProcessed, @Notes, @UserId, @AdminResponse)", conn);

            cmd.Parameters.AddWithValue("@ClientName", req.ClientName);
            cmd.Parameters.AddWithValue("@Email", req.Email);
            cmd.Parameters.AddWithValue("@RequestDate", req.RequestDate);
            cmd.Parameters.AddWithValue("@IsProcessed", req.IsProcessed);
            cmd.Parameters.AddWithValue("@Notes", req.Notes ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@UserId", req.UserId);
            cmd.Parameters.AddWithValue("@AdminResponse", req.AdminResponse ?? (object)DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public List<ConsultationRequest> GetAllConsultationRequests()
        {
            var list = new List<ConsultationRequest>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("SELECT * FROM ConsultationRequests", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ConsultationRequest
                {
                    Id = (int)reader["Id"],
                    ClientName = reader["ClientName"].ToString(),
                    Email = reader["Email"].ToString(),
                    RequestDate = (DateTime)reader["RequestDate"],
                    IsProcessed = (bool)reader["IsProcessed"],
                    Notes = reader["Notes"].ToString(),
                    UserId = (int)reader["UserId"],
                    AdminResponse = reader["AdminResponse"].ToString(),
                });
            }
            return list;
        }

        public void UpdateConsultationRequest(ConsultationRequest req)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand(@"
            UPDATE ConsultationRequests SET
            ClientName = @ClientName,
            Email = @Email,
            RequestDate = @RequestDate,
            IsProcessed = @IsProcessed,
            Notes = @Notes,
            UserId = @UserId,
            AdminResponse = @AdminResponse
            WHERE Id = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", req.Id);
            cmd.Parameters.AddWithValue("@ClientName", req.ClientName);
            cmd.Parameters.AddWithValue("@Email", req.Email);
            cmd.Parameters.AddWithValue("@RequestDate", req.RequestDate);
            cmd.Parameters.AddWithValue("@IsProcessed", req.IsProcessed);
            cmd.Parameters.AddWithValue("@Notes", req.Notes ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@UserId", req.UserId);
            cmd.Parameters.AddWithValue("@AdminResponse", req.AdminResponse ?? (object)DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public void DeleteConsultationRequest(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("DELETE FROM ConsultationRequests WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }

        public void AddOrder(Order o)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand(@"
            INSERT INTO Orders (ClientName, Email, TitleService, Notes, Adress, Status, OrderDate, ServiceId, UserId)
            VALUES (@ClientName, @Email, @TitleService, @Notes, @Adress, @Status, @OrderDate, @ServiceId, @UserId)", conn);

            cmd.Parameters.AddWithValue("@ClientName", o.ClientName);
            cmd.Parameters.AddWithValue("@Email", o.Email);
            cmd.Parameters.AddWithValue("@TitleService", o.TitleService);
            cmd.Parameters.AddWithValue("@Notes", o.Notes);
            cmd.Parameters.AddWithValue("@Adress", o.Adress);
            cmd.Parameters.AddWithValue("@Status", o.Status);
            cmd.Parameters.AddWithValue("@OrderDate", o.OrderDate);
            cmd.Parameters.AddWithValue("@ServiceId", o.ServiceId);
            cmd.Parameters.AddWithValue("@UserId", (object?)o.UserId ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public List<Order> GetAllOrders()
        {
            var list = new List<Order>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("SELECT * FROM Orders", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Order
                {
                    OrderId = (int)reader["OrderId"],
                    ClientName = reader["ClientName"].ToString(),
                    Email = reader["Email"].ToString(),
                    TitleService = reader["TitleService"].ToString(),
                    Notes = reader["Notes"].ToString(),
                    Adress = reader["Adress"].ToString(),
                    Status = reader["Status"].ToString(),
                    OrderDate = (DateTime)reader["OrderDate"],
                    ServiceId = (int)reader["ServiceId"],
                    UserId = reader["UserId"] == DBNull.Value ? null : (int?)reader["UserId"]
                });
            }
            return list;
        }

        public void UpdateOrder(Order o)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand(@"
            UPDATE Orders SET
            ClientName = @ClientName,
            Email = @Email,
            TitleService = @TitleService,
            Notes = @Notes,
            Adress = @Adress,
            Status = @Status,
            OrderDate = @OrderDate,
            ServiceId = @ServiceId,
            UserId = @UserId
            WHERE OrderId = @OrderId", conn);

            cmd.Parameters.AddWithValue("@OrderId", o.OrderId);
            cmd.Parameters.AddWithValue("@ClientName", o.ClientName);
            cmd.Parameters.AddWithValue("@Email", o.Email);
            cmd.Parameters.AddWithValue("@TitleService", o.TitleService);
            cmd.Parameters.AddWithValue("@Notes", o.Notes);
            cmd.Parameters.AddWithValue("@Adress", o.Adress);
            cmd.Parameters.AddWithValue("@Status", o.Status);
            cmd.Parameters.AddWithValue("@OrderDate", o.OrderDate);
            cmd.Parameters.AddWithValue("@ServiceId", o.ServiceId);
            cmd.Parameters.AddWithValue("@UserId", (object?)o.UserId ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public void DeleteOrder(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("DELETE FROM Orders WHERE OrderId = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }

        public void AddReview(Review review)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand(@"
            INSERT INTO Reviews (Content, Rating, CreatedAt, UserId, OrderId)
            VALUES (@Content, @Rating, @CreatedAt, @UserId, @OrderId)", conn);

            cmd.Parameters.AddWithValue("@Content", review.Comment);
            cmd.Parameters.AddWithValue("@Rating", review.Rating);
            cmd.Parameters.AddWithValue("@CreatedAt", review.ReviewDate);
            cmd.Parameters.AddWithValue("@UserId", review.UserId);
            cmd.Parameters.AddWithValue("@OrderId", review.ServiceId);

            cmd.ExecuteNonQuery();
        }

        public List<Review> GetAllReviews()
        {
            var list = new List<Review>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("SELECT * FROM Reviews", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Review
                {
                    ReviewId = (int)reader["Id"],
                    Comment = reader["Content"].ToString(),
                    Rating = (int)reader["Rating"],
                    ReviewDate = (DateTime)reader["CreatedAt"],
                    UserId = (int)reader["UserId"],
                    ServiceId = (int)reader["OrderId"]
                });
            }
            return list;
        }

        public void UpdateReview(Review review)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand(@"
            UPDATE Reviews SET
            Content = @Content,
            Rating = @Rating,
            CreatedAt = @CreatedAt,
            UserId = @UserId,
            OrderId = @OrderId
            WHERE Id = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", review.ReviewId);
            cmd.Parameters.AddWithValue("@Content", review.Comment);
            cmd.Parameters.AddWithValue("@Rating", review.Rating);
            cmd.Parameters.AddWithValue("@CreatedAt", review.ReviewDate);
            cmd.Parameters.AddWithValue("@UserId", review.UserId);
            cmd.Parameters.AddWithValue("@OrderId", review.ServiceId);

            cmd.ExecuteNonQuery();
        }

        public void DeleteReview(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("DELETE FROM Reviews WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }

        public void AddUser(User user)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand(@"
            INSERT INTO Users (Username, Email, PasswordHash, Role, RegisteredAt)
            VALUES (@Username, @Email, @PasswordHash, @Role)", conn);

            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@Role", user.IsAdmin);

            cmd.ExecuteNonQuery();
        }

        public List<User> GetAllUsers()
        {
            var list = new List<User>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("SELECT * FROM Users", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new User
                {
                    UserId = (int)reader["Id"],
                    Username = reader["Username"].ToString(),
                    Email = reader["Email"].ToString(),
                    PasswordHash = reader["PasswordHash"].ToString(),
                    IsAdmin = (bool)reader["Role"]
                }); 
            }
            return list;
        }

        public void UpdateUser(User user)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand(@"
            UPDATE Users SET
            Username = @Username,
            Email = @Email,
            PasswordHash = @PasswordHash,
            Role = @Role,
            RegisteredAt = @RegisteredAt
            WHERE Id = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", user.UserId);
            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@Role", user.IsAdmin);

            cmd.ExecuteNonQuery();
        }

        public void DeleteUser(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("DELETE FROM Users WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }


        public void AddService(Service service)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var tran = conn.BeginTransaction();

            try
            {
                var cmd = new SqlCommand(@"
                INSERT INTO Services 
                (Title, Description, Rating, IsAvailable, ImagePath, Price, Duration, Category, DiscountPercent)
                VALUES 
                (@Title, @Description, @Rating, @IsAvailable, @ImagePath, @Price, @Duration, @Category, @DiscountPercent)", conn, tran);

                cmd.Parameters.AddWithValue("@Title", service.Title);
                cmd.Parameters.AddWithValue("@Description", service.Description);
                cmd.Parameters.AddWithValue("@Rating", service.Rating);
                cmd.Parameters.AddWithValue("@IsAvailable", service.IsAvailable);
                cmd.Parameters.AddWithValue("@ImagePath", service.ImagePath);
                cmd.Parameters.AddWithValue("@Price", service.Price);
                cmd.Parameters.AddWithValue("@Duration", service.Duration);
                cmd.Parameters.AddWithValue("@Category", service.Category);
                cmd.Parameters.AddWithValue("@DiscountPercent", service.DiscountPercent);

                cmd.ExecuteNonQuery();
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public List<Service> GetAllServices()
        {
            var services = new List<Service>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand("SELECT * FROM Services", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                services.Add(new Service
                {
                    ServiceId = (int)reader["ServiceId"],
                    Title = reader["Title"].ToString(),
                    Description = reader["Description"].ToString(),
                    Rating = Convert.ToDouble(reader["Rating"]),
                    IsAvailable = (bool)reader["IsAvailable"],
                    ImagePath = reader["ImagePath"].ToString(),
                    Price = Convert.ToDouble(reader["Price"]),
                    Duration = reader["Duration"].ToString(),
                    Category = reader["Category"].ToString(),
                    DiscountPercent = reader["DiscountPercent"] != DBNull.Value ? Convert.ToInt32(reader["DiscountPercent"]) : 0
                });
            }

            return services;
        }

        public void UpdateService(Service service)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var tran = conn.BeginTransaction();

            try
            {
                var cmd = new SqlCommand(@"
                UPDATE Services SET
                    Title = @Title,
                    Description = @Description,
                    Rating = @Rating,
                    IsAvailable = @IsAvailable,
                    ImagePath = @ImagePath,
                    Price = @Price,
                    Duration = @Duration,
                    Category = @Category,
                    DiscountPercent = @DiscountPercent
                WHERE ServiceId = @ServiceId", conn, tran);

                cmd.Parameters.AddWithValue("@ServiceId", service.ServiceId);
                cmd.Parameters.AddWithValue("@Title", service.Title);
                cmd.Parameters.AddWithValue("@Description", service.Description);
                cmd.Parameters.AddWithValue("@Rating", service.Rating);
                cmd.Parameters.AddWithValue("@IsAvailable", service.IsAvailable);
                cmd.Parameters.AddWithValue("@ImagePath", service.ImagePath);
                cmd.Parameters.AddWithValue("@Price", service.Price);
                cmd.Parameters.AddWithValue("@Duration", service.Duration);
                cmd.Parameters.AddWithValue("@Category", service.Category);
                cmd.Parameters.AddWithValue("@DiscountPercent", service.DiscountPercent);

                cmd.ExecuteNonQuery();
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public void DeleteService(int serviceId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var tran = conn.BeginTransaction();

            try
            {
                var cmd = new SqlCommand("DELETE FROM Services WHERE ServiceId = @ServiceId", conn, tran);
                cmd.Parameters.AddWithValue("@ServiceId", serviceId);
                cmd.ExecuteNonQuery();
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public Service GetServiceById(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand("SELECT * FROM Services WHERE ServiceId = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Service
                {
                    ServiceId = (int)reader["ServiceId"],
                    Title = reader["Title"].ToString(),
                    Description = reader["Description"].ToString(),
                    Rating = Convert.ToDouble(reader["Rating"]),
                    IsAvailable = (bool)reader["IsAvailable"],
                    ImagePath = reader["ImagePath"].ToString(),
                    Price = Convert.ToDouble(reader["Price"]),
                    Duration = reader["Duration"].ToString(),
                    Category = reader["Category"].ToString(),
                    DiscountPercent = reader["DiscountPercent"] != DBNull.Value ? Convert.ToInt32(reader["DiscountPercent"]) : 0
                };
            }

            return null;
        }
    }


}

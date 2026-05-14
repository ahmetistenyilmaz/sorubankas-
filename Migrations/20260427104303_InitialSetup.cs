using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SoruBankasi.Migrations
{
    /// <inheritdoc />
    public partial class InitialSetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Subjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Icon = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    SubjectId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tests_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Content = table.Column<string>(type: "TEXT", nullable: false),
                    OptionA = table.Column<string>(type: "TEXT", nullable: false),
                    OptionB = table.Column<string>(type: "TEXT", nullable: false),
                    OptionC = table.Column<string>(type: "TEXT", nullable: false),
                    OptionD = table.Column<string>(type: "TEXT", nullable: false),
                    CorrectOption = table.Column<string>(type: "TEXT", nullable: false),
                    TestId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Questions_Tests_TestId",
                        column: x => x.TestId,
                        principalTable: "Tests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Subjects",
                columns: new[] { "Id", "Icon", "Name" },
                values: new object[,]
                {
                    { 1, "🌐", "Web Programlama" },
                    { 2, "🗄️", "Veritabanı" },
                    { 3, "🌍", "Genel Kültür" }
                });

            migrationBuilder.InsertData(
                table: "Tests",
                columns: new[] { "Id", "Name", "SubjectId" },
                values: new object[,]
                {
                    { 1, "HTML Temelleri", 1 },
                    { 2, "CSS Temelleri", 1 },
                    { 3, "SQL Temelleri", 2 },
                    { 4, "İlişkisel Veritabanı", 2 },
                    { 5, "Coğrafya", 3 },
                    { 6, "Bilim", 3 }
                });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "Content", "CorrectOption", "OptionA", "OptionB", "OptionC", "OptionD", "TestId" },
                values: new object[,]
                {
                    { 1, "HTML'nin açılımı nedir?", "A", "HyperText Markup Language", "High Tech Modern Language", "HyperTransfer Markup Language", "HyperText Modern Layout", 1 },
                    { 2, "Tarayıcı sekmesinde görünen sayfa başlığını belirleyen HTML etiketi hangisidir?", "B", "head", "title", "header", "h1", 1 },
                    { 3, "HTML'de köprü (hyperlink) oluşturmak için hangi etiket kullanılır?", "D", "link", "url", "href", "a", 1 },
                    { 4, "Web sayfasına resim eklemek için hangi HTML etiketi kullanılır?", "B", "picture", "img", "image", "src", 1 },
                    { 5, "Sırasız (madde imli) liste oluşturmak için hangi HTML etiketi kullanılır?", "C", "ol", "list", "ul", "li", 1 },
                    { 6, "CSS'nin açılımı nedir?", "C", "Computer Style Sheets", "Creative Style System", "Cascading Style Sheets", "Colorful Style Sheets", 2 },
                    { 7, "Bir öğenin arka plan rengini ayarlamak için hangi CSS özelliği kullanılır?", "B", "color", "background-color", "bgcolor", "back-color", 2 },
                    { 8, "Tüm paragraf (p) etiketlerinin yazı rengini mavi yapan CSS kuralı hangisidir?", "C", "p.color = blue", ".p { color: blue; }", "p { color: blue; }", "#p { color: blue; }", 2 },
                    { 9, "CSS kutu modelinde içerik ile kenarlık (border) arasındaki iç boşluk nedir?", "D", "margin", "border", "spacing", "padding", 2 },
                    { 10, "CSS'de 'display: flex;' özelliği ne işe yarar?", "C", "Öğeyi tamamen gizler", "Öğeyi 90 derece döndürür", "Esnek kutu (flexbox) düzeni oluşturur", "Öğeyi sayfaya sabitler", 2 },
                    { 11, "Bir tablodan tüm kayıtları seçmek için hangi SQL komutu kullanılır?", "C", "GET * FROM tablo", "FETCH * FROM tablo", "SELECT * FROM tablo", "READ * FROM tablo", 3 },
                    { 12, "Tabloya yeni kayıt eklemek için hangi SQL komutu kullanılır?", "D", "ADD INTO", "APPEND", "CREATE ROW", "INSERT INTO", 3 },
                    { 13, "SQL'de WHERE komutu ne amaçla kullanılır?", "B", "Kayıtları sıralamak", "Kayıtları filtrelemek", "Kayıtları gruplamak", "Tabloları birleştirmek", 3 },
                    { 14, "Mevcut bir kaydı güncellemek için hangi SQL komutu kullanılır?", "C", "MODIFY", "EDIT", "UPDATE", "CHANGE", 3 },
                    { 15, "Bir tablodan kayıt silmek için hangi SQL komutu kullanılır?", "D", "REMOVE", "DROP", "ERASE", "DELETE", 3 },
                    { 16, "PRIMARY KEY (Birincil Anahtar) hangi özelliğe sahiptir?", "D", "NULL değer alabilir", "Tekrar eden değerler içerebilir", "Yalnızca sayısal olabilir", "Benzersizdir ve NULL olamaz", 4 },
                    { 17, "FOREIGN KEY (Yabancı Anahtar) ne için kullanılır?", "C", "Birincil anahtar oluşturmak için", "Verileri şifrelemek için", "İki tablo arasında ilişki kurmak için", "Performans indeksi oluşturmak için", 4 },
                    { 18, "Hangi JOIN türü yalnızca her iki tabloda eşleşen satırları döndürür?", "C", "LEFT JOIN", "RIGHT JOIN", "INNER JOIN", "FULL OUTER JOIN", 4 },
                    { 19, "Bir tablodaki toplam satır sayısını döndüren SQL fonksiyonu hangisidir?", "B", "SUM()", "COUNT()", "TOTAL()", "NUM()", 4 },
                    { 20, "SQL'de GROUP BY ifadesi ne işe yarar?", "B", "Belirtilen kayıtları siler", "Kayıtları belirli bir sütuna göre gruplar", "Kayıtları küçükten büyüğe sıralar", "İki tabloyu birleştirir", 4 },
                    { 21, "Türkiye'nin başkenti hangi şehirdir?", "C", "İstanbul", "İzmir", "Ankara", "Bursa", 5 },
                    { 22, "Dünyanın en uzun nehri hangisidir?", "B", "Amazon", "Nil", "Mississippi", "Yangtze", 5 },
                    { 23, "Dünyanın en büyük okyanusu hangisidir?", "D", "Atlantik", "Hint", "Arktik", "Pasifik", 5 },
                    { 24, "Avrupa'nın en yüksek dağı hangisidir?", "B", "Mont Blanc", "Elbrus", "Matterhorn", "Grossglockner", 5 },
                    { 25, "2024 itibarıyla en kalabalık nüfusa sahip ülke hangisidir?", "C", "Çin", "ABD", "Hindistan", "Endonezya", 5 },
                    { 26, "Suyun kimyasal formülü nedir?", "D", "HO", "H3O", "O2H", "H2O", 6 },
                    { 27, "Işığın boşluktaki hızı saniyede yaklaşık kaç kilometredir?", "C", "100.000 km/s", "200.000 km/s", "300.000 km/s", "400.000 km/s", 6 },
                    { 28, "DNA'nın açılımı nedir?", "B", "Dynamic Nuclear Acid", "Deoxyribonucleic Acid", "Double Nucleic Array", "Dehydrated Nucleic Acid", 6 },
                    { 29, "Periyodik tabloda 'O' simgesi hangi elementi temsil eder?", "C", "Altın", "Osmiyum", "Oksijen", "Ozon", 6 },
                    { 30, "Newton'un kaç tane hareket yasası vardır?", "D", "2", "4", "5", "3", 6 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Questions_TestId",
                table: "Questions",
                column: "TestId");

            migrationBuilder.CreateIndex(
                name: "IX_Tests_SubjectId",
                table: "Tests",
                column: "SubjectId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Tests");

            migrationBuilder.DropTable(
                name: "Subjects");
        }
    }
}

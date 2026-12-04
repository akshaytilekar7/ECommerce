using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EC.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class addCaseTypesRealData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
              table: "CaseTypes",
              columns: new[] { "Id", "Name" },
              values: new object[,]
              {
                    { 1, "Business" },
                    { 2, "Individual" }
              });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}

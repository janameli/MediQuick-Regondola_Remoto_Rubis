using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MediQuick.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clinics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Barangay = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ContactNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    OperatingHours = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clinics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FirstAidGuides",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Steps = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FirstAidGuides", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Barangay = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ContactNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppointmentRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClinicId = table.Column<int>(type: "int", nullable: false),
                    RequestedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppointmentRequests_Clinics_ClinicId",
                        column: x => x.ClinicId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AppointmentRequests_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Entity = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EntityId = table.Column<int>(type: "int", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EmergencyReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    LocationName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Latitude = table.Column<double>(type: "float", nullable: true),
                    Longitude = table.Column<double>(type: "float", nullable: true),
                    ReportedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmergencyReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmergencyReports_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Clinics",
                columns: new[] { "Id", "Address", "Barangay", "ContactNumber", "IsActive", "Latitude", "Longitude", "Name", "OperatingHours" },
                values: new object[,]
                {
                    { 1, "Purok 1, Brgy. Nagas, Polangui, Albay", "Nagas", "052-123-4001", true, 13.2941, 123.4901, "Nagas Barangay Health Center", "Mon-Fri 8:00 AM – 5:00 PM" },
                    { 2, "Purok 2, Brgy. San Francisco, Polangui, Albay", "San Francisco", "052-123-4002", true, 13.2875, 123.4855, "San Francisco Health Station", "Mon-Sat 8:00 AM – 4:00 PM" },
                    { 3, "Purok 3, Brgy. Sto. Domingo, Polangui, Albay", "Sto. Domingo", "052-123-4003", true, 13.282, 123.47799999999999, "Sto. Domingo Barangay Clinic", "Mon-Fri 7:00 AM – 3:00 PM" },
                    { 4, "Purok 1, Brgy. San Isidro, Polangui, Albay", "San Isidro", "052-123-4004", true, 13.295999999999999, 123.501, "San Isidro Health Center", "Mon-Fri 8:00 AM – 5:00 PM" },
                    { 5, "Purok 2, Brgy. Ubaliw, Polangui, Albay", "Ubaliw", "052-123-4005", true, 13.279999999999999, 123.492, "Ubaliw Barangay Health Post", "Tue, Thu, Sat 8:00 AM – 12:00 PM" }
                });

            migrationBuilder.InsertData(
                table: "FirstAidGuides",
                columns: new[] { "Id", "Category", "ImageUrl", "IsActive", "LastUpdated", "Steps", "Title" },
                values: new object[,]
                {
                    { 1, "Burns", null, true, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "1. Remove the person from the source of heat immediately.\n2. Cool the burn under cool (not cold) running water for at least 10 minutes.\n3. Do NOT apply ice, butter, toothpaste, or any home remedy to the burn.\n4. Remove jewelry or tight items near the burned area before swelling begins.\n5. Cover the burn loosely with a clean non-stick bandage or cling wrap.\n6. Do NOT pop any blisters — this increases the risk of infection.\n7. Give an over-the-counter pain reliever such as paracetamol if available.\n8. Seek medical attention for burns larger than 3 cm, burns on the face, hands, feet, or genitals, or any third-degree burn.", "How to Treat Burns" },
                    { 2, "Choking", null, true, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "1. Ask the person \"Are you choking?\" — if they can speak or cough, encourage them to keep coughing.\n2. If they cannot speak, cough, or breathe, call for emergency help immediately.\n3. Stand behind the person and give up to 5 firm back blows between the shoulder blades using the heel of your hand.\n4. If back blows do not work, perform the Heimlich maneuver: wrap your arms around their waist, make a fist with one hand just above the navel, grasp it with the other hand, and give up to 5 quick upward abdominal thrusts.\n5. Alternate between 5 back blows and 5 abdominal thrusts until the object is expelled or the person loses consciousness.\n6. If the person becomes unconscious, lower them carefully to the floor and begin CPR.\n7. For infants under 1 year old, use 5 back slaps and 5 chest thrusts — never abdominal thrusts.\n8. Seek medical attention after any choking episode even if the object was removed.", "First Aid for Choking" },
                    { 3, "Fractures", null, true, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "1. Keep the injured person still and calm. Do not attempt to straighten or move the broken bone.\n2. Immobilize the injury using a splint: use a rolled newspaper, cardboard, or stiff material padded with cloth.\n3. Extend the splint beyond the joints above and below the fracture site.\n4. Tie the splint in place using bandages, strips of cloth, or neckties — not too tightly.\n5. Elevate the injured limb if possible to reduce swelling.\n6. Apply a cold pack wrapped in cloth to the injured area for 20 minutes to reduce swelling and pain.\n7. If the bone is protruding through the skin (open fracture), cover it with a clean cloth — do NOT push it back.\n8. Watch for signs of shock (pale skin, rapid breathing, fainting) and keep the person warm.\n9. Transport the person to the nearest clinic or hospital as soon as possible.", "Managing Fractures and Broken Bones" },
                    { 4, "Bleeding", null, true, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "1. Protect yourself by wearing gloves or using a plastic bag if available before touching blood.\n2. Apply firm, direct pressure to the wound using a clean cloth, gauze, or bandage.\n3. Do NOT remove the cloth if it becomes soaked — add more material on top and continue pressing.\n4. Maintain continuous pressure for at least 10–15 minutes without lifting the cloth to check.\n5. If bleeding is on a limb and life-threatening, apply a tourniquet 2–3 inches above the wound. Note the exact time it was applied.\n6. Elevate the injured body part above the level of the heart if possible.\n7. Do NOT remove embedded objects from the wound — stabilize them in place with bandaging.\n8. Keep the person lying down and warm to prevent shock.\n9. Call for emergency help or transport to hospital immediately for severe or uncontrolled bleeding.", "Controlling Severe Bleeding" },
                    { 5, "Drowning", null, true, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "1. Ensure your own safety before entering the water. Use a rope, float, or pole to assist from the shore if possible.\n2. Call for emergency help as soon as you identify a drowning person.\n3. Once the person is out of the water, check for responsiveness by tapping their shoulder and calling out loudly.\n4. If unresponsive and not breathing normally, begin CPR immediately.\n5. Give 30 chest compressions: place hands on the center of the chest and push down hard and fast.\n6. Give 2 rescue breaths: tilt the head back, lift the chin, pinch the nose, and breathe into the mouth until the chest rises.\n7. Continue cycles of 30 compressions and 2 breaths until the person breathes or help arrives.\n8. If the person vomits, turn them on their side to clear the airway, then resume CPR.\n9. Even if the person appears to recover, always transport them to a hospital — secondary drowning can occur hours later.", "First Aid for Drowning" },
                    { 6, "Poisoning", null, true, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "1. Ensure the area is safe and remove the person from the source of poison if it is environmental.\n2. Identify the type of poison if possible: ingested, inhaled, skin contact, or injection.\n3. Call Poison Control or emergency services immediately. Be ready to describe the substance, amount, and time of exposure.\n4. For ingested poison: do NOT induce vomiting unless specifically instructed by Poison Control.\n5. For skin contact: remove contaminated clothing and rinse the skin with large amounts of water for 15–20 minutes.\n6. For eye exposure: rinse the eye with clean water or saline continuously for 15–20 minutes.\n7. For inhaled poison: move the person to fresh air immediately.\n8. If the person is unconscious but breathing, place them in the recovery position (on their side).\n9. Do NOT give food, water, or any neutralizing substance without guidance from a medical professional.\n10. Bring the container or a sample of the poison to the hospital for identification.", "First Aid for Poisoning" },
                    { 7, "Disaster", null, true, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "1. Stay calm and do not panic. Your clear thinking is the most important tool in a disaster.\n2. TYPHOON — Before: secure loose objects, prepare a go-bag (water, food, medicines, documents, flashlight, radio). EARTHQUAKE — Drop, Cover, and Hold On under a sturdy table away from windows.\n3. After a typhoon: wait for official all-clear before going outside. Watch for flooding, landslides, and downed power lines.\n4. After an earthquake: check yourself and others for injuries before moving. Expect aftershocks.\n5. Do NOT use elevators after an earthquake.\n6. Check for gas leaks: if you smell gas, open windows, leave the building, and do not use electrical switches.\n7. Administer first aid to injured persons using the appropriate guide for their injury type.\n8. Tune to official radio broadcasts (NDRRMC / local DRRM office) for instructions and updates.\n9. Move to the nearest evacuation center if your home is unsafe or under a mandatory evacuation order.\n10. Do not return home until authorities declare it safe to do so.", "Emergency Response During Disasters (Typhoon / Earthquake)" },
                    { 8, "Fever", null, true, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "1. Move the person to a cool, shaded, or air-conditioned area immediately.\n2. Have the person rest and remove excess clothing.\n3. For fever (38°C / 100.4°F or higher): give paracetamol at the correct dose. Do NOT give aspirin to children.\n4. Apply a damp, cool (not ice cold) cloth to the forehead, neck, armpits, and groin.\n5. Encourage the person to drink cool water or oral rehydration solution if they are conscious and can swallow.\n6. For heat stroke (temperature above 40°C / 104°F with confusion, rapid pulse, or loss of consciousness): this is a medical emergency — call for help immediately.\n7. Do NOT give fluids to an unconscious person.\n8. Fan the person while misting their skin with cool water to bring the temperature down rapidly.\n9. Place ice packs (wrapped in cloth) at the neck, armpits, and groin if available.\n10. Transport to the nearest clinic or hospital without delay. Heat stroke can be fatal if not treated quickly.", "Managing High Fever and Heat Stroke" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Barangay", "ContactNumber", "CreatedAt", "Email", "FullName", "IsActive", "PasswordHash", "Role" },
                values: new object[,]
                {
                    { 1, "Poblacion", "09171234567", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@mediquick.ph", "MediQuick Administrator", true, "$2a$11$4bFUibNOR4kYEw6kn6yZhOG1IiZHrGtnq1v0R.9HZECj7SScCYChG", "Admin" },
                    { 2, "Nagas", "09281234567", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "health@mediquick.ph", "Maria Santos", true, "$2a$11$//vMRH1U2cEg8q.XrRXMje9xwAf3QZosK0PCaGeGzwvD/i5JqLJPy", "HealthWorker" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentRequests_ClinicId",
                table: "AppointmentRequests",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentRequests_UserId",
                table: "AppointmentRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyReports_UserId",
                table: "EmergencyReports",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppointmentRequests");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "EmergencyReports");

            migrationBuilder.DropTable(
                name: "FirstAidGuides");

            migrationBuilder.DropTable(
                name: "Clinics");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}

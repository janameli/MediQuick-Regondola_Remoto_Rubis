using Microsoft.EntityFrameworkCore;
using MediQuick.Models;

namespace MediQuick.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // ── DbSets ────────────────────────────────────────────────────────────
        public DbSet<ApplicationUser>    Users               { get; set; }
        public DbSet<FirstAidGuide>      FirstAidGuides      { get; set; }
        public DbSet<Clinic>             Clinics             { get; set; }
        public DbSet<EmergencyReport>    EmergencyReports    { get; set; }
        public DbSet<AppointmentRequest> AppointmentRequests { get; set; }
        public DbSet<AuditLog>           AuditLogs           { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Fluent API: Relationships ─────────────────────────────────────

            // EmergencyReport → ApplicationUser (restrict delete to preserve reports)
            modelBuilder.Entity<EmergencyReport>()
                .HasOne(r => r.User)
                .WithMany(u => u.EmergencyReports)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // AppointmentRequest → ApplicationUser
            modelBuilder.Entity<AppointmentRequest>()
                .HasOne(a => a.User)
                .WithMany(u => u.AppointmentRequests)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // AppointmentRequest → Clinic
            modelBuilder.Entity<AppointmentRequest>()
                .HasOne(a => a.Clinic)
                .WithMany(c => c.AppointmentRequests)
                .HasForeignKey(a => a.ClinicId)
                .OnDelete(DeleteBehavior.Restrict);

            // AuditLog → ApplicationUser
            modelBuilder.Entity<AuditLog>()
                .HasOne(l => l.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // ── Column type for long text fields ──────────────────────────────
            modelBuilder.Entity<FirstAidGuide>()
                .Property(g => g.Steps)
                .HasColumnType("nvarchar(max)");

            // ── Indexes ───────────────────────────────────────────────────────
            modelBuilder.Entity<ApplicationUser>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // ── Seed Data ─────────────────────────────────────────────────────
            SeedData(modelBuilder);
        }

        private static void SeedData(ModelBuilder modelBuilder)
        {
            // ── Users ─────────────────────────────────────────────────────────
            // Passwords are BCrypt hashed. Plain-text equivalents:
            //   Admin:       Admin@MediQuick2025!
            //   HealthWorker: Health@MediQuick2025!
            modelBuilder.Entity<ApplicationUser>().HasData(
                new ApplicationUser
                {
                    Id           = 1,
                    FullName     = "MediQuick Administrator",
                    Email        = "admin@mediquick.ph",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@MediQuick2025!"),
                    Role         = "Admin",
                    Barangay     = "Poblacion",
                    ContactNumber = "09171234567",
                    CreatedAt    = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    IsActive     = true
                },
                new ApplicationUser
                {
                    Id           = 2,
                    FullName     = "Maria Santos",
                    Email        = "health@mediquick.ph",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Health@MediQuick2025!"),
                    Role         = "HealthWorker",
                    Barangay     = "Nagas",
                    ContactNumber = "09281234567",
                    CreatedAt    = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    IsActive     = true
                }
            );

            // ── Clinics (5 Polangui Barangays) ────────────────────────────────
            modelBuilder.Entity<Clinic>().HasData(
                new Clinic
                {
                    Id             = 1,
                    Name           = "Nagas Barangay Health Center",
                    Address        = "Purok 1, Brgy. Nagas, Polangui, Albay",
                    Barangay       = "Nagas",
                    ContactNumber  = "052-123-4001",
                    Latitude       = 13.2941,
                    Longitude      = 123.4901,
                    OperatingHours = "Mon-Fri 8:00 AM – 5:00 PM",
                    IsActive       = true
                },
                new Clinic
                {
                    Id             = 2,
                    Name           = "San Francisco Health Station",
                    Address        = "Purok 2, Brgy. San Francisco, Polangui, Albay",
                    Barangay       = "San Francisco",
                    ContactNumber  = "052-123-4002",
                    Latitude       = 13.2875,
                    Longitude      = 123.4855,
                    OperatingHours = "Mon-Sat 8:00 AM – 4:00 PM",
                    IsActive       = true
                },
                new Clinic
                {
                    Id             = 3,
                    Name           = "Sto. Domingo Barangay Clinic",
                    Address        = "Purok 3, Brgy. Sto. Domingo, Polangui, Albay",
                    Barangay       = "Sto. Domingo",
                    ContactNumber  = "052-123-4003",
                    Latitude       = 13.2820,
                    Longitude      = 123.4780,
                    OperatingHours = "Mon-Fri 7:00 AM – 3:00 PM",
                    IsActive       = true
                },
                new Clinic
                {
                    Id             = 4,
                    Name           = "San Isidro Health Center",
                    Address        = "Purok 1, Brgy. San Isidro, Polangui, Albay",
                    Barangay       = "San Isidro",
                    ContactNumber  = "052-123-4004",
                    Latitude       = 13.2960,
                    Longitude      = 123.5010,
                    OperatingHours = "Mon-Fri 8:00 AM – 5:00 PM",
                    IsActive       = true
                },
                new Clinic
                {
                    Id             = 5,
                    Name           = "Ubaliw Barangay Health Post",
                    Address        = "Purok 2, Brgy. Ubaliw, Polangui, Albay",
                    Barangay       = "Ubaliw",
                    ContactNumber  = "052-123-4005",
                    Latitude       = 13.2800,
                    Longitude      = 123.4920,
                    OperatingHours = "Tue, Thu, Sat 8:00 AM – 12:00 PM",
                    IsActive       = true
                }
            );

            // ── First-Aid Guides (one per category) ───────────────────────────
            var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<FirstAidGuide>().HasData(
                new FirstAidGuide
                {
                    Id          = 1,
                    Title       = "How to Treat Burns",
                    Category    = "Burns",
                    Steps       = "1. Remove the person from the source of heat immediately.\n2. Cool the burn under cool (not cold) running water for at least 10 minutes.\n3. Do NOT apply ice, butter, toothpaste, or any home remedy to the burn.\n4. Remove jewelry or tight items near the burned area before swelling begins.\n5. Cover the burn loosely with a clean non-stick bandage or cling wrap.\n6. Do NOT pop any blisters — this increases the risk of infection.\n7. Give an over-the-counter pain reliever such as paracetamol if available.\n8. Seek medical attention for burns larger than 3 cm, burns on the face, hands, feet, or genitals, or any third-degree burn.",
                    LastUpdated = seedDate,
                    IsActive    = true
                },
                new FirstAidGuide
                {
                    Id          = 2,
                    Title       = "First Aid for Choking",
                    Category    = "Choking",
                    Steps       = "1. Ask the person \"Are you choking?\" — if they can speak or cough, encourage them to keep coughing.\n2. If they cannot speak, cough, or breathe, call for emergency help immediately.\n3. Stand behind the person and give up to 5 firm back blows between the shoulder blades using the heel of your hand.\n4. If back blows do not work, perform the Heimlich maneuver: wrap your arms around their waist, make a fist with one hand just above the navel, grasp it with the other hand, and give up to 5 quick upward abdominal thrusts.\n5. Alternate between 5 back blows and 5 abdominal thrusts until the object is expelled or the person loses consciousness.\n6. If the person becomes unconscious, lower them carefully to the floor and begin CPR.\n7. For infants under 1 year old, use 5 back slaps and 5 chest thrusts — never abdominal thrusts.\n8. Seek medical attention after any choking episode even if the object was removed.",
                    LastUpdated = seedDate,
                    IsActive    = true
                },
                new FirstAidGuide
                {
                    Id          = 3,
                    Title       = "Managing Fractures and Broken Bones",
                    Category    = "Fractures",
                    Steps       = "1. Keep the injured person still and calm. Do not attempt to straighten or move the broken bone.\n2. Immobilize the injury using a splint: use a rolled newspaper, cardboard, or stiff material padded with cloth.\n3. Extend the splint beyond the joints above and below the fracture site.\n4. Tie the splint in place using bandages, strips of cloth, or neckties — not too tightly.\n5. Elevate the injured limb if possible to reduce swelling.\n6. Apply a cold pack wrapped in cloth to the injured area for 20 minutes to reduce swelling and pain.\n7. If the bone is protruding through the skin (open fracture), cover it with a clean cloth — do NOT push it back.\n8. Watch for signs of shock (pale skin, rapid breathing, fainting) and keep the person warm.\n9. Transport the person to the nearest clinic or hospital as soon as possible.",
                    LastUpdated = seedDate,
                    IsActive    = true
                },
                new FirstAidGuide
                {
                    Id          = 4,
                    Title       = "Controlling Severe Bleeding",
                    Category    = "Bleeding",
                    Steps       = "1. Protect yourself by wearing gloves or using a plastic bag if available before touching blood.\n2. Apply firm, direct pressure to the wound using a clean cloth, gauze, or bandage.\n3. Do NOT remove the cloth if it becomes soaked — add more material on top and continue pressing.\n4. Maintain continuous pressure for at least 10–15 minutes without lifting the cloth to check.\n5. If bleeding is on a limb and life-threatening, apply a tourniquet 2–3 inches above the wound. Note the exact time it was applied.\n6. Elevate the injured body part above the level of the heart if possible.\n7. Do NOT remove embedded objects from the wound — stabilize them in place with bandaging.\n8. Keep the person lying down and warm to prevent shock.\n9. Call for emergency help or transport to hospital immediately for severe or uncontrolled bleeding.",
                    LastUpdated = seedDate,
                    IsActive    = true
                },
                new FirstAidGuide
                {
                    Id          = 5,
                    Title       = "First Aid for Drowning",
                    Category    = "Drowning",
                    Steps       = "1. Ensure your own safety before entering the water. Use a rope, float, or pole to assist from the shore if possible.\n2. Call for emergency help as soon as you identify a drowning person.\n3. Once the person is out of the water, check for responsiveness by tapping their shoulder and calling out loudly.\n4. If unresponsive and not breathing normally, begin CPR immediately.\n5. Give 30 chest compressions: place hands on the center of the chest and push down hard and fast.\n6. Give 2 rescue breaths: tilt the head back, lift the chin, pinch the nose, and breathe into the mouth until the chest rises.\n7. Continue cycles of 30 compressions and 2 breaths until the person breathes or help arrives.\n8. If the person vomits, turn them on their side to clear the airway, then resume CPR.\n9. Even if the person appears to recover, always transport them to a hospital — secondary drowning can occur hours later.",
                    LastUpdated = seedDate,
                    IsActive    = true
                },
                new FirstAidGuide
                {
                    Id          = 6,
                    Title       = "First Aid for Poisoning",
                    Category    = "Poisoning",
                    Steps       = "1. Ensure the area is safe and remove the person from the source of poison if it is environmental.\n2. Identify the type of poison if possible: ingested, inhaled, skin contact, or injection.\n3. Call Poison Control or emergency services immediately. Be ready to describe the substance, amount, and time of exposure.\n4. For ingested poison: do NOT induce vomiting unless specifically instructed by Poison Control.\n5. For skin contact: remove contaminated clothing and rinse the skin with large amounts of water for 15–20 minutes.\n6. For eye exposure: rinse the eye with clean water or saline continuously for 15–20 minutes.\n7. For inhaled poison: move the person to fresh air immediately.\n8. If the person is unconscious but breathing, place them in the recovery position (on their side).\n9. Do NOT give food, water, or any neutralizing substance without guidance from a medical professional.\n10. Bring the container or a sample of the poison to the hospital for identification.",
                    LastUpdated = seedDate,
                    IsActive    = true
                },
                new FirstAidGuide
                {
                    Id          = 7,
                    Title       = "Emergency Response During Disasters (Typhoon / Earthquake)",
                    Category    = "Disaster",
                    Steps       = "1. Stay calm and do not panic. Your clear thinking is the most important tool in a disaster.\n2. TYPHOON — Before: secure loose objects, prepare a go-bag (water, food, medicines, documents, flashlight, radio). EARTHQUAKE — Drop, Cover, and Hold On under a sturdy table away from windows.\n3. After a typhoon: wait for official all-clear before going outside. Watch for flooding, landslides, and downed power lines.\n4. After an earthquake: check yourself and others for injuries before moving. Expect aftershocks.\n5. Do NOT use elevators after an earthquake.\n6. Check for gas leaks: if you smell gas, open windows, leave the building, and do not use electrical switches.\n7. Administer first aid to injured persons using the appropriate guide for their injury type.\n8. Tune to official radio broadcasts (NDRRMC / local DRRM office) for instructions and updates.\n9. Move to the nearest evacuation center if your home is unsafe or under a mandatory evacuation order.\n10. Do not return home until authorities declare it safe to do so.",
                    LastUpdated = seedDate,
                    IsActive    = true
                },
                new FirstAidGuide
                {
                    Id          = 8,
                    Title       = "Managing High Fever and Heat Stroke",
                    Category    = "Fever",
                    Steps       = "1. Move the person to a cool, shaded, or air-conditioned area immediately.\n2. Have the person rest and remove excess clothing.\n3. For fever (38°C / 100.4°F or higher): give paracetamol at the correct dose. Do NOT give aspirin to children.\n4. Apply a damp, cool (not ice cold) cloth to the forehead, neck, armpits, and groin.\n5. Encourage the person to drink cool water or oral rehydration solution if they are conscious and can swallow.\n6. For heat stroke (temperature above 40°C / 104°F with confusion, rapid pulse, or loss of consciousness): this is a medical emergency — call for help immediately.\n7. Do NOT give fluids to an unconscious person.\n8. Fan the person while misting their skin with cool water to bring the temperature down rapidly.\n9. Place ice packs (wrapped in cloth) at the neck, armpits, and groin if available.\n10. Transport to the nearest clinic or hospital without delay. Heat stroke can be fatal if not treated quickly.",
                    LastUpdated = seedDate,
                    IsActive    = true
                }
            );
        }
    }
}

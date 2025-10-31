using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;
using WebApplicationTest.Models;

namespace WebApplicationTest.Context;

public partial class VilleContaxt : DbContext
{
    public VilleContaxt()
    {
    }

    public VilleContaxt(DbContextOptions<VilleContaxt> options)
        : base(options)
    {
    }

    public virtual DbSet<VillesFranceFree> VillesFranceFrees { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;user=root;database=villes_tests", Microsoft.EntityFrameworkCore.ServerVersion.Parse("9.1.0-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<VillesFranceFree>(entity =>
        {
            entity.HasKey(e => e.VilleId).HasName("PRIMARY");

            entity
                .ToTable("villes_france_free")
                .HasCharSet("utf8mb3")
                .UseCollation("utf8mb3_general_ci");

            entity.HasIndex(e => e.VilleCodeCommune, "ville_code_commune").IsUnique();

            entity.HasIndex(e => e.VilleCodePostal, "ville_code_postal");

            entity.HasIndex(e => e.VilleDepartement, "ville_departement");

            entity.HasIndex(e => new { e.VilleLongitudeDeg, e.VilleLatitudeDeg }, "ville_longitude_latitude_deg");

            entity.HasIndex(e => e.VilleNom, "ville_nom");

            entity.HasIndex(e => e.VilleNomMetaphone, "ville_nom_metaphone");

            entity.HasIndex(e => e.VilleNomReel, "ville_nom_reel");

            entity.HasIndex(e => e.VilleNomSimple, "ville_nom_simple");

            entity.HasIndex(e => e.VilleNomSoundex, "ville_nom_soundex");

            entity.HasIndex(e => e.VillePopulation2010, "ville_population_2010");

            entity.HasIndex(e => e.VilleSlug, "ville_slug").IsUnique();

            entity.Property(e => e.VilleId)
                .HasColumnType("mediumint unsigned")
                .HasColumnName("ville_id");
            entity.Property(e => e.VilleAmdi).HasColumnName("ville_amdi");
            entity.Property(e => e.VilleArrondissement).HasColumnName("ville_arrondissement");
            entity.Property(e => e.VilleCanton)
                .HasMaxLength(4)
                .HasColumnName("ville_canton");
            entity.Property(e => e.VilleCodeCommune)
                .HasMaxLength(5)
                .HasColumnName("ville_code_commune");
            entity.Property(e => e.VilleCodePostal).HasColumnName("ville_code_postal");
            entity.Property(e => e.VilleCommune)
                .HasMaxLength(3)
                .HasColumnName("ville_commune");
            entity.Property(e => e.VilleDensite2010).HasColumnName("ville_densite_2010");
            entity.Property(e => e.VilleDepartement)
                .HasMaxLength(3)
                .HasColumnName("ville_departement");
            entity.Property(e => e.VilleLatitudeDeg).HasColumnName("ville_latitude_deg");
            entity.Property(e => e.VilleLatitudeDms)
                .HasMaxLength(8)
                .HasColumnName("ville_latitude_dms");
            entity.Property(e => e.VilleLatitudeGrd)
                .HasMaxLength(8)
                .HasColumnName("ville_latitude_grd");
            entity.Property(e => e.VilleLongitudeDeg).HasColumnName("ville_longitude_deg");
            entity.Property(e => e.VilleLongitudeDms)
                .HasMaxLength(9)
                .HasColumnName("ville_longitude_dms");
            entity.Property(e => e.VilleLongitudeGrd)
                .HasMaxLength(9)
                .HasColumnName("ville_longitude_grd");
            entity.Property(e => e.VilleNom)
                .HasMaxLength(45)
                .HasColumnName("ville_nom");
            entity.Property(e => e.VilleNomMetaphone)
                .HasMaxLength(22)
                .HasColumnName("ville_nom_metaphone");
            entity.Property(e => e.VilleNomReel)
                .HasMaxLength(45)
                .HasColumnName("ville_nom_reel");
            entity.Property(e => e.VilleNomSimple)
                .HasMaxLength(45)
                .HasColumnName("ville_nom_simple");
            entity.Property(e => e.VilleNomSoundex)
                .HasMaxLength(20)
                .HasColumnName("ville_nom_soundex");
            entity.Property(e => e.VillePopulation1999)
                .HasColumnType("mediumint unsigned")
                .HasColumnName("ville_population_1999");
            entity.Property(e => e.VillePopulation2010)
                .HasColumnType("mediumint unsigned")
                .HasColumnName("ville_population_2010");
            entity.Property(e => e.VillePopulation2012)
                .HasComment("approximatif")
                .HasColumnType("mediumint unsigned")
                .HasColumnName("ville_population_2012");
            entity.Property(e => e.VilleSlug).HasColumnName("ville_slug");
            entity.Property(e => e.VilleSurface).HasColumnName("ville_surface");
            entity.Property(e => e.VilleZmax)
                .HasColumnType("mediumint")
                .HasColumnName("ville_zmax");
            entity.Property(e => e.VilleZmin)
                .HasColumnType("mediumint")
                .HasColumnName("ville_zmin");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

using System;
using System.Collections.Generic;

namespace WebApplicationTest.Models;

public partial class VillesFranceFree
{
    public uint VilleId { get; set; }

    public string? VilleDepartement { get; set; }

    public string? VilleSlug { get; set; }

    public string? VilleNom { get; set; }

    public string? VilleNomSimple { get; set; }

    public string? VilleNomReel { get; set; }

    public string? VilleNomSoundex { get; set; }

    public string? VilleNomMetaphone { get; set; }

    public string? VilleCodePostal { get; set; }

    public string? VilleCommune { get; set; }

    public string VilleCodeCommune { get; set; } = null!;

    public ushort? VilleArrondissement { get; set; }

    public string? VilleCanton { get; set; }

    public ushort? VilleAmdi { get; set; }

    public uint? VillePopulation2010 { get; set; }

    public uint? VillePopulation1999 { get; set; }

    /// <summary>
    /// approximatif
    /// </summary>
    public uint? VillePopulation2012 { get; set; }

    public int? VilleDensite2010 { get; set; }

    public float? VilleSurface { get; set; }

    public float? VilleLongitudeDeg { get; set; }

    public float? VilleLatitudeDeg { get; set; }

    public string? VilleLongitudeGrd { get; set; }

    public string? VilleLatitudeGrd { get; set; }

    public string? VilleLongitudeDms { get; set; }

    public string? VilleLatitudeDms { get; set; }

    public int? VilleZmin { get; set; }

    public int? VilleZmax { get; set; }
}

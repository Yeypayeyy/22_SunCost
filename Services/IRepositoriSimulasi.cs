using System;
using System.Collections.Generic;
using SunCost.Models;

namespace SunCost.Services;

/// <summary>Kontrak penyimpanan skenario. Dipenuhi oleh versi PostgreSQL (aplikasi) dan SQLite (pengujian offline).</summary>
public interface IRepositoriSimulasi
{
    bool simpan(SimulasiSkenario s);
    List<SimulasiSkenario> ambilSemua();
    SimulasiSkenario? ambilById(string id);
    bool hapus(string id);
    List<PanelSurya> ambilSemuaPanel();
    List<TarifListrikPLN> ambilSemuaTarif();
    DataRadiasi? cariDataRadiasi(double latitude, double longitude, DateTime sejak);
}
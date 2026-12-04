using Sportstatistik.Models;

namespace Sportstatistik.Services;

/// <summary>
/// Observer Designmönster(behövs för krav i uppgiften) en observatör får veta när ett lag når 80 % eller 100 % av truppgränsen som precis i SquardWarning.cs
/// SquadLimitService (subjektet) känner bara till det här interfacet. En ny reaktion på varningen,
/// till exempel ett mail till lagledaren, blir en ny klass, utan att SquadLimitService ändras
/// </summary>
public interface ISquadWarningObserver
{
    void OnSquadWarning(SquadWarning warning);
}
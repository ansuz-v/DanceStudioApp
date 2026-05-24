using DanceStudioApp.Domain.Entities;

namespace DanceStudioApp.Domain.Interfaces;

public interface IClassObserver
{
    void OnSpotOpened(DanceClass danceClass);
}
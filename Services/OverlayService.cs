using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TaskBoard.Services
{
    public class OverlayService
    {
        public bool IsOpen { get; private set; }
        public string? Route { get; private set; }

        public event Action? OnChange;

        public void Open(string route)
        {
            IsOpen = true;
            Route = route;
            OnChange?.Invoke();
        }

        public void Close()
        {
            IsOpen = false;
            Route = null;
            OnChange?.Invoke();
        }
    }
}
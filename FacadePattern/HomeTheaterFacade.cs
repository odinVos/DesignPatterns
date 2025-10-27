using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacadePattern
{
    internal class HomeTheaterFacade
    {
        public HomeTheaterFacade(Amplifier amp, PopcornPopper popcornPopper, TheaterLights lights, Projector projector, DvdPlayer dvdPlayer, Screen screen, CdPlayer cdPlayer, Tuner tuner ) { 
            this.amp = amp;
            this.lights = lights;
            this.screen = screen;
            this.popcornPopper = popcornPopper;
            this.projector = projector;
            this.dvdPlayer = dvdPlayer;
            this.cdPlayer = cdPlayer;
            this.tuner = tuner;
        }

        Amplifier amp;
        CdPlayer cdPlayer;
        DvdPlayer dvdPlayer;
        PopcornPopper popcornPopper;
        Projector projector;
        Screen screen;
        TheaterLights lights;
        Tuner tuner;

        public void WatchMovie(String movie)
        {
            popcornPopper.On();
            popcornPopper.Pop();

            lights.Dim(10);

            screen.Down();

            projector.On();
            projector.SetInput(dvdPlayer); 
            projector.WideScreenMode();

            amp.On();
            amp.SetDvd(dvdPlayer);
            amp.SetSurroundSound();
            amp.SetVolume(5);

            dvdPlayer.On();
            dvdPlayer.Play(movie);
        }

        public void EndMovie()
        {
            popcornPopper.Off();

            lights.Off();

            screen.Up();

            projector.Off();

            amp.Off();

            dvdPlayer.Off();
        }

        public void ListenToCd()
        {

        }

        public void EndCd()
        {

        }

        public void ListenToRadio()
        {

        }

        public void EndRadio()
        {

        }
    }
}

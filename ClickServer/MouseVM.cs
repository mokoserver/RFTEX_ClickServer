using System;
using System.ComponentModel;
using System.Windows.Input;

namespace MOKO.ClickServer
{
    public class MouseVM : INotifyPropertyChanged
    {
        private int x;
        public int X
        {
            get
            {
                return x;
            }
            set
            {
                x = value;
                OnPropertyChanged(new PropertyChangedEventArgs("X"));
            }
        }

        private int y;
        public int Y
        {
            get
            {
                return y;
            }
            set
            {
                y = value;
                OnPropertyChanged(new PropertyChangedEventArgs("Y"));
            }
        }

        private string path;
        public string Path
        {
            get
            {
                return path;
            }
            set
            {
                path = value;
                OnPropertyChanged(new PropertyChangedEventArgs("Path"));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler h = PropertyChanged;
            if (h != null)
                h(this, e);
        }

        private ICommand _mouseMoveCommand;
        public ICommand MouseMoveCommand
        {
            get
            {
                return _mouseMoveCommand ?? (_mouseMoveCommand = new CommandHandler(() => MouseMoveAction(), () => CanExecute));
            }
        }

        private ICommand _mouseLeftClickCommand;
        public ICommand MouseLeftClickCommand
        {
            get
            {
                return _mouseLeftClickCommand ?? (_mouseLeftClickCommand = new CommandHandler(() => MouseLeftClickAction(), () => CanExecute));
            }
        }

        private ICommand _mouseRightClickCommand;
        public ICommand MouseRightClickCommand
        {
            get
            {
                return _mouseRightClickCommand ?? (_mouseRightClickCommand = new CommandHandler(() => MouseRightClickAction(), () => CanExecute));
            }
        }

        private ICommand _mouseMiddleClickCommand;
        public ICommand MouseMiddleClickCommand
        {
            get
            {
                return _mouseMiddleClickCommand ?? (_mouseMiddleClickCommand = new CommandHandler(() => MouseMiddleClickAction(), () => CanExecute));
            }
        }

        private ICommand _GetCoordinatesCommnd;
        public ICommand GetCoordinatesCommnd
        {
            get
            {
                return _GetCoordinatesCommnd ?? (_GetCoordinatesCommnd = new CommandHandler(() => GetCoordinatesAction(), () => CanExecute));
            }
        }

        private ICommand _ScreenshotCommand;

        public ICommand ScreenshotCommand
        {
            get
            {
                return _ScreenshotCommand ?? (_ScreenshotCommand = new CommandHandler(() => ScreenshotAction(), () => CanExecute));
            }
        }


        public bool CanExecute
        {
            get
            {
                return true;
            }
        }

        public void MouseMoveAction()
        {
            MouseClickNetLib.MouseClickNet.MouseClickInvoke(X, Y, 0x01);
        }

        public void MouseLeftClickAction()
        {
            MouseClickNetLib.MouseClickNet.MouseClickInvoke(X, Y, 0x01);
            MouseClickNetLib.MouseClickNet.MouseClickInvoke(X, Y, 0x02);
            MouseClickNetLib.MouseClickNet.MouseClickInvoke(X, Y, 0x04);
        }

        public void MouseRightClickAction()
        {
            MouseClickNetLib.MouseClickNet.MouseClickInvoke(X, Y, 0x01);
            MouseClickNetLib.MouseClickNet.MouseClickInvoke(X, Y, 0x08);
            MouseClickNetLib.MouseClickNet.MouseClickInvoke(X, Y, 0x10);
        }

        public void MouseMiddleClickAction()
        {
            MouseClickNetLib.MouseClickNet.MouseClickInvoke(X, Y, 0x01);
            MouseClickNetLib.MouseClickNet.MouseClickInvoke(X, Y, 0x0020);
            MouseClickNetLib.MouseClickNet.MouseClickInvoke(X, Y, 0x0040);
        }

        public string GetCoordinatesAction()
        {
            return MouseClickNetLib.MouseClickNet.GetPrevMouseCoord() ;
        }

        public string ScreenshotAction()
        {
            string res = MouseClickNetLib.MouseClickNet.Screenshot();
            return res;
        }
    }
}

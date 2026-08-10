using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Frontend.Model;
using Frontend.Model.Controllers;
using IntroSE.Forum.Frontend;



namespace Frontend.ViewModel
{
    internal class boardViewVM : Notifiable
    {
        public BoardModel Board { get; }
        public string WelcomeMessage { get { return $"Board Owner: {Board.BoardOwner}  Board Name: {Board.BoardName}"; } }
        private ObservableCollection<TaskModel> _allInProgressTask;
        public ObservableCollection<TaskModel> AllInProgressTask 
        { 
            get => _allInProgressTask; 
            private set { _allInProgressTask = value; RaisePropertyChanged(nameof(AllInProgressTask)); } 
        }

        private ObservableCollection<TaskModel> _allDoneTask;
        public ObservableCollection<TaskModel> AllDoneTask 
        { 
            get => _allDoneTask; 
            private set { _allDoneTask = value; RaisePropertyChanged(nameof(AllDoneTask)); } 
        }

        private ObservableCollection<TaskModel> _allBacklogTask;
        public ObservableCollection<TaskModel> AllBacklogTask 
        { 
            get => _allBacklogTask; 
            private set { _allBacklogTask = value; RaisePropertyChanged(nameof(AllBacklogTask)); } 
        }

        private ObservableCollection<string> _boardMembers;
        public ObservableCollection<string> BoardMembers 
        { 
            get => _boardMembers; 
            private set 
            { 
                _boardMembers = value; 
                RaisePropertyChanged(nameof(BoardMembers)); 
                RaisePropertyChanged(nameof(BoardMembersAsString)); 
            } 
        }

        public string BoardMembersAsString => _boardMembers == null ? "Board members: " : "Board members: " + string.Join(", ", _boardMembers);

        BoardController boardController = ControllerFactory.Instance.BoardController;

        

        public boardViewVM(BoardModel board)
        {
            Board = board;
            // Initialize with empty collections to prevent null bindings
            AllInProgressTask = new ObservableCollection<TaskModel>();
            AllDoneTask = new ObservableCollection<TaskModel>();
            AllBacklogTask = new ObservableCollection<TaskModel>();
            _boardMembers = new ObservableCollection<string>();

            // Load data asynchronously to avoid blocking the UI thread
            Task.Run(() =>
            {
                var inProg = boardController.GetInProgressObserver(Board.BoardOwner, Board.BoardName);
                var done = boardController.GetDoneObserver(Board.BoardOwner, Board.BoardName);
                var backlog = boardController.GetBacklogObserver(Board.BoardOwner, Board.BoardName);
                var members = boardController.GetBoardMembers(Board.BoardOwner, Board.BoardName);

                App.Current.Dispatcher.Invoke(() =>
                {
                    AllInProgressTask = inProg;
                    AllDoneTask = done;
                    AllBacklogTask = backlog;
                    BoardMembers = members;
                });
            });
        }
    }
}

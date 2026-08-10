using IntroSE.Forum.Frontend;
using IntroSE.Kanban.Backend.ServiceLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frontend.Model
{
    internal class BoardModel : Notifiable
    {
        private string _boardName;
        public string BoardName 
        { 
            get => _boardName; 
            set { _boardName = value; RaisePropertyChanged(nameof(BoardName)); } 
        }

        private string _boardOwner;
        public string BoardOwner 
        { 
            get => _boardOwner; 
            set { _boardOwner = value; RaisePropertyChanged(nameof(BoardOwner)); } 
        }

        private List<string> _boardMembers;
        public List<string> boardMembers 
        { 
            get => _boardMembers; 
            set { _boardMembers = value; RaisePropertyChanged(nameof(boardMembers)); } 
        }

        internal BoardModel(BoardSL<TaskSL> board)
        {
            BoardName = board.BoardName;
            BoardOwner = board.BoardOwner;
            boardMembers = board.Members;
        }

        private bool isSelected;
        public bool IsSelected
        {
            get => isSelected;
            set
            {
                if (isSelected != value)
                {
                    isSelected = value;
                    RaisePropertyChanged(nameof(IsSelected));
                }
            }
        }
    }
}

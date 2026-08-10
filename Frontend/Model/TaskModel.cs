using IntroSE.Kanban.Backend.ServiceLayer;
using System;
using IntroSE.Forum.Frontend;

namespace Frontend.Model
{
    internal class TaskModel : Notifiable
    {
        private string _title;
        public string Title 
        { 
            get => _title; 
            set { _title = value; RaisePropertyChanged(nameof(Title)); }
        }

        private DateTime _dueDate;
        public DateTime DueDate 
        { 
            get => _dueDate; 
            set { _dueDate = value; RaisePropertyChanged(nameof(DueDate)); }
        }

        private DateTime _creationTime;
        public DateTime CreationTime 
        { 
            get => _creationTime; 
            set { _creationTime = value; RaisePropertyChanged(nameof(CreationTime)); }
        }

        private string _assignee;
        public string Assignee 
        { 
            get => _assignee; 
            set { _assignee = value; RaisePropertyChanged(nameof(Assignee)); }
        }

        internal TaskModel(TaskSL task) 
        { 
            Title = task.Title;
            DueDate = task.DueDate;
            Assignee = task.Assignee;
            CreationTime = task.CreationTime;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_Celebrity_MSSQL
{
    public class Repository : IRepository
    {

        Context context;

        public Repository() { this.context = new Context(); }

        public Repository(string connectionString) { this.context = new Context(connectionString); }

        public static IRepository Create() { return new Repository(); }

        public static IRepository Create(string connectionString) { return new Repository(connectionString); }

        public List<Celebrity> GetAllCelebrities() { return this.context.Celebrities.ToList<Celebrity>(); }

        public Celebrity? GetCelebrityById(int id)
        {
            return context.Celebrities.FirstOrDefault(c => c.Id == id);
        }

        public bool AddCelebrity(Celebrity celebrity)
        {
            if (celebrity != null)
            {
                context.Celebrities.Add(celebrity);
                context.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool DelCelebrity(int id)
        {
            var celebrity = GetCelebrityById(id);
            if (celebrity != null)
            {
                context.Celebrities.Remove(celebrity);
                context.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool UpdCelebrity(int id, Celebrity celebrity)
        {
            var celebrityToUpdate = GetCelebrityById(id);

            if (celebrityToUpdate != null)
            {
                celebrityToUpdate.FullName = celebrity.FullName;
                celebrityToUpdate.Nationality = celebrity.Nationality;
                celebrityToUpdate.ReqPhotoPath = celebrity.ReqPhotoPath;

                context.SaveChanges();
                return true;
            }
            else
            {
                return AddCelebrity(celebrity);
            }
        }

        public List<Lifeevent> GetAllLifeevents() { return this.context.Lifeevents.ToList<Lifeevent>(); }

        public Lifeevent? GetLifeeventById(int id)
        {
            return context.Lifeevents.FirstOrDefault(l => l.Id == id);
        }

        public bool AddLifeevent(Lifeevent lifeevent)
        {
            if (lifeevent != null)
            {
                context.Lifeevents.Add(lifeevent);
                context.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool DelLifeevent(int id)
        {
            var lifeevent = GetLifeeventById((int)id);
            if (lifeevent != null)
            {
                context.Lifeevents.Remove(lifeevent);
                context.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool UpdLifeevent(int id, Lifeevent lifeevent)
        {
            var lifeeventToUpdate = GetLifeeventById(id);

            if (lifeeventToUpdate != null)
            {
                lifeeventToUpdate.CelebrityId = lifeevent.CelebrityId;
                lifeeventToUpdate.Date = lifeevent.Date;
                lifeeventToUpdate.Description = lifeevent.Description;
                lifeeventToUpdate.ReqPhotoPath = lifeevent.ReqPhotoPath;

                context.SaveChanges();
                return true;
            }
            else
            {
                return AddLifeevent(lifeevent);
            }
        }

        public List<Lifeevent> GetLifeeventsByCelebrityId(int celebrityId)
        {
            var listOfEvents = context.Lifeevents.Where(listOfEvents => listOfEvents.CelebrityId == celebrityId).ToList();
            if (listOfEvents.Count == 0)
            {
                return new List<Lifeevent>();
            }
            return listOfEvents;
        }

        public Celebrity? GetCelebrityByLifeeventId(int lifeeventId)
        {
            var lifeevent = GetLifeeventById(lifeeventId);
            if (lifeevent == null)
                throw new Exception($"Событие с ID {lifeeventId} не найдено.");

            var celebrity = GetCelebrityById(lifeevent.CelebrityId);
            if (celebrity == null)
                throw new Exception($"Знаменитость с ID {lifeevent.CelebrityId} не найдена.");

            return celebrity;
        }

        public int GetCelebrityIdByName(string name)
        {
            var getCeleb = context.Celebrities.FirstOrDefault(n => n.FullName.Contains(name));
            if (getCeleb != null)
            {
                return getCeleb.Id;
            }
            else
            {
                throw new Exception($"Знаменитость с именем '{name}' не найдена.");
            }
        }
        public void Dispose()
        {
            context.Dispose();
        }
    }
}

using Lilama_Ecommerce.Models.MVVM;

namespace iakademi46CORE_Proje.Models.Concrete
{
    public class StatusRepository
    {
        iakademi46Context context = new iakademi46Context();
        public List<Status> Get()
        {
            List<Status>? statuses = context.Statuses?.ToList();
            return statuses;

        }

        public bool Add(Status status)
        {
            try
            {
                context.Statuses?.Add(status);
                context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public Status Get(int? id)
        {
            Status? status = context.Statuses?.FirstOrDefault(c => c.StatusID == id);
            return status;
        }

        public bool Update(Status status)
        {
            try
            {
                context.Statuses?.Update(status);
                context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                Status? status = context.Statuses?.FirstOrDefault(c => c.StatusID == id);
                status.Active = false;
                context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
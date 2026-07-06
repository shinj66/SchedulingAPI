using SchedulingAPI.Models;

namespace SchedulingAPI.Business
{
    public class AppService
    {
        private readonly List<Schedule> schedules = new();
        private int nextId = 1;

        public List<Schedule> GetSchedules()
        {
            return schedules;
        }

        public Schedule? GetSchedule(int id)
        {
            return schedules.FirstOrDefault(s => s.Id == id);
        }

        public Schedule AddSchedule(Schedule schedule)
        {
            schedule.Id = nextId++;
            schedules.Add(schedule);

            return schedule;
        }

        public bool UpdateSchedule(int id, Schedule updatedSchedule)
        {
            var schedule = GetSchedule(id);

            if (schedule == null)
                return false;

            schedule.Subject = updatedSchedule.Subject;
            schedule.Professor = updatedSchedule.Professor;
            schedule.Room = updatedSchedule.Room;
            schedule.Day = updatedSchedule.Day;
            schedule.Time = updatedSchedule.Time;

            return true;
        }

        public bool DeleteSchedule(int id)
        {
            var schedule = GetSchedule(id);

            if (schedule == null)
                return false;

            schedules.Remove(schedule);

            return true;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6Lib
{
    public class Publisher
    {
        private List<ISubscriber> subscribers;
        private string eventname;
        public Publisher(string eventname)
        {
            this.eventname = eventname;
            subscribers = new List<ISubscriber>();
        }
        public void subscribe(ISubscriber subscriber)
        {
            subscribers.Add(subscriber);
        }
        public bool unsubscribe(ISubscriber subscriber)
        {
            if (subscribers.Remove(subscriber))
            {
                return true;
            }
            return false;
        }
        public int notify()
        {
            foreach (ISubscriber subscriber in subscribers)
            {
                subscriber.update(eventname);
            }
            return subscribers.Count;
        }
    }
}
using System;


namespace ManagerConsoleApp
{
    public class Manager<T> : IManager<T> where T : BaseEntity
    {
        private readonly List<T> _entities = new List<T>();

        public void Add(T entity)
        {
            if (_entities.Any(e => e.Id == entity.Id))
            {
                Console.WriteLine($" Id {entity.Id} artıq mövcuddur. Əlavə edilmədi!");
                return;
            }

            _entities.Add(entity);
            Console.WriteLine($" Obyekt (Id: {entity.Id}) uğurla əlavə olundu.");
        }

        public void Remove(int id)
        {
            var entity = _entities.FirstOrDefault(e => e.Id == id);
            if (entity == null)
            {
                Console.WriteLine($" Id {id} ilə obyekt tapılmadı. Silinmədi!");
                return;
            }

            _entities.Remove(entity);
            Console.WriteLine($" Id {id} ilə obyekt uğurla silindi.");
        }

        public void Update(T entity)
        {
            var existing = _entities.FirstOrDefault(e => e.Id == entity.Id);
            if (existing == null)
            {
                Console.WriteLine($" Id {entity.Id} ilə obyekt tapılmadı. Yenilənmədi!");
                return;
            }

            int index = _entities.IndexOf(existing);
            _entities[index] = entity;
            Console.WriteLine($" Id {entity.Id} ilə obyekt uğurla yeniləndi.");
        }

        public T GetById(int id)
        {
            var entity = _entities.FirstOrDefault(e => e.Id == id);
            if (entity == null)
            {
                Console.WriteLine($" Id {id} ilə obyekt tapılmadı!");
                return null;
            }

            Console.WriteLine($" Tapıldı: {entity}");
            return entity;
        }

        public List<T> GetAll()
        {
            if (_entities.Count == 0)
            {
                Console.WriteLine(" Siyahı boşdur.");
                return new List<T>();
            }

            Console.WriteLine(" Siyahıdakı bütün obyektlər:");
            foreach (var e in _entities)
            {
                Console.WriteLine(e);
            }

            return _entities;
        }
    }
}

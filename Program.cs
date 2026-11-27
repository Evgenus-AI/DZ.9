
using System;
using System.Collections.Generic;

// Общий интерфейс для всех игр.
// Любая новая игра должна реализовать эти три метода.
interface IGame
{
    string GetName();
    string GetDescription();
    void Play(Team team);
}

// Класс команды.
class Team
{
    public string Country { get; private set; }
    public int MembersCount { get; private set; }

    public Team(string country, int membersCount)
    {
        Country = country;
        MembersCount = membersCount;
    }

    public void ShowInfo()
    {
        Console.WriteLine(
            "Команда: " + Country +
            ", участников: " + MembersCount);
    }
}

// Первая игра — Пляж.
class BeachGame : IGame
{
    public string GetName()
    {
        return "Пляж";
    }

    public string GetDescription()
    {
        return "Команда должна построить песчаный замок.";
    }

    public void Play(Team team)
    {
        Console.WriteLine(team.Country +
            ": строит самый красивый песчаный замок!");
    }
}

// Вторая игра — Мышеловка.
class MousetrapGame : IGame
{
    public string GetName()
    {
        return "Мышеловка";
    }

    public string GetDescription()
    {
        return "Участники должны пройти полосу препятствий.";
    }

    public void Play(Team team)
    {
        Console.WriteLine(team.Country +
            ": проходит полосу препятствий, не задев ловушки!");
    }
}

// Третья игра — Море.
class SeaGame : IGame
{
    public string GetName()
    {
        return "Море";
    }

    public string GetDescription()
    {
        return "Команда должна преодолеть водное испытание.";
    }

    public void Play(Team team)
    {
        Console.WriteLine(team.Country +
            ": преодолевает водное испытание!");
    }
}

// Четвертая игра — Рыбалка.
class FishingGame : IGame
{
    public string GetName()
    {
        return "Рыбалка";
    }

    public string GetDescription()
    {
        return "Участники должны поймать как можно больше рыбы.";
    }

    public void Play(Team team)
    {
        Console.WriteLine(team.Country +
            ": отправляется на рыбалку!");
    }
}

// Пятая игра — Почтальоны.
class PostmenGame : IGame
{
    public string GetName()
    {
        return "Почтальоны";
    }

    public string GetDescription()
    {
        return "Команда должна доставить письма по адресам.";
    }

    public void Play(Team team)
    {
        Console.WriteLine(team.Country +
            ": доставляет письма по адресам!");
    }
}

// Шестая игра — Горка.
class SlideGame : IGame
{
    public string GetName()
    {
        return "Горка";
    }

    public string GetDescription()
    {
        return "Участники должны быстрее остальных пройти горку.";
    }

    public void Play(Team team)
    {
        Console.WriteLine(team.Country +
            ": проходит испытание на горке!");
    }
}

// Наша собственная игра.
class ObstacleCourseGame : IGame
{
    public string GetName()
    {
        return "Полоса препятствий";
    }

    public string GetDescription()
    {
        return "Команда должна преодолеть полосу препятствий на скорость.";
    }

    public void Play(Team team)
    {
        Console.WriteLine(team.Country +
            ": преодолевает полосу препятствий на скорость!");
    }
}

// Главный класс соревнований.
// Он не зависит от конкретных классов игр.
class RaceOrganizer
{
    private List<Team> teams;
    private List<IGame> games;

    public RaceOrganizer(List<Team> teams, List<IGame> games)
    {
        this.teams = teams;
        this.games = games;
    }

    // Запуск соревнований.
    public void StartCompetition()
    {
        Console.WriteLine("\n========== БОЛЬШИЕ ГОНКИ ==========\n");

        Console.WriteLine("Участники соревнований:");

        foreach (Team team in teams)
        {
            team.ShowInfo();
        }

        // Проходим по всем играм.
        foreach (IGame game in games)
        {
            Console.WriteLine("\n==================================");
            Console.WriteLine("Игра: " + game.GetName());
            Console.WriteLine("Описание: " + game.GetDescription());
            Console.WriteLine("==================================");

            // В каждой игре участвуют все команды.
            foreach (Team team in teams)
            {
                game.Play(team);
            }
        }

        Console.WriteLine("\n========== СОРЕВНОВАНИЯ ЗАВЕРШЕНЫ ==========");
    }

    // Метод позволяет провести дополнительную игру,
    // не изменяя основной функционал организатора.
    public void StartExtraGame(IGame game)
    {
        Console.WriteLine("\n========== ДОПОЛНИТЕЛЬНАЯ ИГРА ==========");
        Console.WriteLine("Игра: " + game.GetName());
        Console.WriteLine("Описание: " + game.GetDescription());

        foreach (Team team in teams)
        {
            game.Play(team);
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Задача: Большие гонки");
        Console.WriteLine("Необходимо провести соревнования между 4 командами.");
        Console.WriteLine("В каждой команде по 15 человек.");
        Console.WriteLine("Каждая команда должна пройти 6 испытаний.\n");

        // Создаем четыре команды.
        List<Team> teams = new List<Team>
        {
            new Team("Россия", 15),
            new Team("Франция", 15),
            new Team("Китай", 15),
            new Team("Казахстан", 15)
        };

        // Создаем список из шести обязательных игр.
        List<IGame> games = new List<IGame>
        {
            new BeachGame(),
            new MousetrapGame(),
            new SeaGame(),
            new FishingGame(),
            new PostmenGame(),
            new SlideGame()
        };

        // Создаем организатора и передаем ему команды и игры.
        RaceOrganizer organizer = new RaceOrganizer(teams, games);

        // Запускаем основные соревнования.
        organizer.StartCompetition();

        // Создаем собственную игру.
        // Основной класс RaceOrganizer менять не пришлось.
        IGame extraGame = new ObstacleCourseGame();

        // Демонстрируем работу новой игры отдельно,
        // чтобы обязательных испытаний осталось ровно шесть.
        organizer.StartExtraGame(extraGame);
    }
}

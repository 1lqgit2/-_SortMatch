using System;
using System.Collections;
using UnityEngine;

namespace SortMatchPuzzle
{
    
    public static class LivesSystem
    {
        public const string TEXT_FULL = "已满！";
        public const string TEXT_TIMESPAN_FORMAT = "{0:mm\\:ss}";
        public const string TEXT_LONG_TIMESPAN_FORMAT = "{0:hh\\:mm\\:ss}";

        public static LivesStatus Status { get; private set; }

        public static int Lives { get => Status.LivesCount; private set => Status.SetLives(value); }
        public static int MaxLivesCount { get; private set; }

        public static bool InfiniteMode { get => Status.InfiniteMode; }

        public static bool IsFull { get => Lives >= MaxLivesCount; }

        public static TimeSpan OneLifeSpan { get; private set; }

        private static Coroutine infiniteModeCoroutine;
        private static Coroutine newLifeCoroutine;

        public static event StatusChangedDelegate StatusChanged;

        public static void Init(LivesData livesData)
        {
            MaxLivesCount = livesData.MaxLivesCount;
            OneLifeSpan = TimeSpan.FromSeconds(livesData.OneLifeRestorationDuration);

            Status = new LivesStatus();

            if (!PlayerPrefs.HasKey("LivesData"))
            {
                Lives = MaxLivesCount;
                SaveLivesData();
            }

            string json = PlayerPrefs.GetString("LivesData");
            LivesSave save = JsonUtility.FromJson<LivesSave>(json);

            Lives = save.LivesCount;

            if (save.InfiniteLives)
            {
                DateTime date = DateTime.FromBinary(save.InfiniteLivesDateBinary);
                if (date > DateTime.Now)
                {
                    TimeSpan span = date - DateTime.Now;

                    EnableInfiniteMode(span.TotalSeconds);
                }
                else
                {
                    Status.SetInfiniteModeState(false);
                }
            }

            if (!Status.InfiniteMode && Lives < MaxLivesCount)
            {
                DateTime lastSavedDate = DateTime.FromBinary(save.NewLifeDateBinary);
                TimeSpan offlineTime = DateTime.Now - lastSavedDate;

                // Check if the NewLifeDate is in the future
                if (offlineTime < TimeSpan.Zero)
                {
                    // NewLifeDate is in the future, set the new life date to lastSavedDate
                    Status.SetNewLifeDate(lastSavedDate);
                    Status.SetNewLifeTimerState(true);

                    // Start the coroutine to handle the life restoration process
                    newLifeCoroutine = CoroutineRunner.Instance.StartCoroutine(LivesCoroutine());
                }
                else
                {
                    // NewLifeDate has already passed, add one life for reaching the NewLifeDate
                    Lives = Mathf.Clamp(Lives + 1, 0, MaxLivesCount);

                    // Check if lives are still not full
                    if (Lives < MaxLivesCount)
                    {
                        // Calculate additional lives that can be added based on the offline time
                        int additionalLives = Math.Max(0, (int)(offlineTime.TotalSeconds / OneLifeSpan.TotalSeconds));

                        if (additionalLives > 0)
                        {
                            // Add the additional lives
                            Lives = Mathf.Clamp(Lives + additionalLives, 0, MaxLivesCount);

                            // Check if lives are still not full
                            if (Lives < MaxLivesCount)
                            {
                                // Calculate the remaining time for the next life
                                TimeSpan remainingTime = TimeSpan.FromSeconds(OneLifeSpan.TotalSeconds - (offlineTime.TotalSeconds % OneLifeSpan.TotalSeconds));

                                // Set the new life date and start the timer
                                Status.SetNewLifeDate(DateTime.Now + remainingTime);
                                Status.SetNewLifeTimerState(true);

                                // Start the coroutine to handle the life restoration process
                                newLifeCoroutine = CoroutineRunner.Instance.StartCoroutine(LivesCoroutine());
                            }
                        }
                        else
                        {
                            // If no additional lives can be added, set the new life date based on the remaining time
                            Status.SetNewLifeDate(DateTime.Now + TimeSpan.FromSeconds(OneLifeSpan.TotalSeconds - offlineTime.TotalSeconds));
                            Status.SetNewLifeTimerState(true);

                            // Start the coroutine to handle the life restoration process
                            newLifeCoroutine = CoroutineRunner.Instance.StartCoroutine(LivesCoroutine());
                        }
                    }
                }
            }

            UpdateStatus();
        }
        private static IEnumerator LivesCoroutine()
        {
            WaitForSeconds wait = new WaitForSeconds(0.25f);

            while (Lives < MaxLivesCount)
            {
                TimeSpan timespan = DateTime.Now - Status.NewLifeDate;

                Status.SetNewLifeTime(timespan);

                if (timespan.Ticks > 0)
                {
                    Lives++;

                    if (Lives < MaxLivesCount)
                    {
                        Status.SetNewLifeDate(DateTime.Now + OneLifeSpan);

                        UpdateStatus();

                        continue;
                    }
                    else
                    {
                        break;
                    }
                }

                UpdateStatus();

                SaveLivesData();

                 yield return wait;
            }

            Status.SetNewLifeTimerState(false);

            UpdateStatus();

            SaveLivesData();

            newLifeCoroutine = null;
        }
        public static void TakeLife(int amount = 1)
        {
            if (InfiniteMode)
                return;

            Lives -= amount;

            if (Lives < 0)
                Lives = 0;

            SaveLivesData();

            UpdateNewLife();
        }
        public static void AddLife(int amount = 1)
        {
            Lives += amount;

            SaveLivesData();

            UpdateNewLife();
        }
        private static void UpdateNewLife()
        {
            if (!InfiniteMode)
            {
                if (Lives >= MaxLivesCount)
                {
                    if (newLifeCoroutine != null)
                    {
                        CoroutineRunner.Instance.StopCoroutine(newLifeCoroutine);

                        newLifeCoroutine = null;
                    }

                    Status.SetNewLifeTimerState(false);
                }
                else
                {
                    if (newLifeCoroutine == null)
                    {
                        Status.SetNewLifeDate(DateTime.Now + OneLifeSpan);
                        Status.SetNewLifeTimerState(true);

                        newLifeCoroutine = CoroutineRunner.Instance.StartCoroutine(LivesCoroutine());
                    }
                }
            }

            SaveLivesData();

            UpdateStatus();
        }
        public static void EnableInfiniteMode(double seconds)
        {
            if (InfiniteMode) return;

            TimeSpan time = TimeSpan.FromSeconds(seconds);

            Status.SetInfiniteModeState(true);
            Status.SetInfiniteModeTime(time);
            Status.SetInfiniteModeDate(DateTime.Now + time);

            Status.SetNewLifeTimerState(false);

            infiniteModeCoroutine = CoroutineRunner.Instance.StartCoroutine(InfiniteLivesCoroutine());
        }
        public static void RewardInfiniteMode(double secondsToAdd)
        {
            Lives = MaxLivesCount;
            TimeSpan remaining = GetUnlimitedLivesRemainingTime();
            TimeSpan newTotal = remaining + TimeSpan.FromSeconds(secondsToAdd);

            Status.SetInfiniteModeState(true);
            Status.SetInfiniteModeTime(newTotal);
            Status.SetInfiniteModeDate(DateTime.Now + newTotal);
            Status.SetNewLifeTimerState(false);

            if (infiniteModeCoroutine != null)
                CoroutineRunner.Instance.StopCoroutine(infiniteModeCoroutine);

            infiniteModeCoroutine = CoroutineRunner.Instance
                .StartCoroutine(InfiniteLivesCoroutine());
        }

        private static IEnumerator InfiniteLivesCoroutine()
        {
            WaitForSeconds wait = new WaitForSeconds(0.25f);
            while (DateTime.Now < Status.InfiniteModeDate)
            {
                TimeSpan time = Status.InfiniteModeDate - DateTime.Now;

                Status.SetInfiniteModeTime(time);

                UpdateStatus();

                SaveLivesData();

                yield return wait;
            }

            Status.SetInfiniteModeState(false);

            if (Lives < MaxLivesCount)
                Status.SetLives(MaxLivesCount);

            UpdateStatus();

            SaveLivesData();

            infiniteModeCoroutine = null;
        }
        private static void UpdateStatus()
        {
            if (!Status.RequireUpdate) return;

            Status.MarkAsUpdated();

            StatusChanged?.Invoke(Status);
        }
        public static string GetFormatedTime(TimeSpan time)
        {

            int totalHours = (int)Math.Abs(time.TotalHours);
            int minutes = Math.Abs(time.Minutes);
            int seconds = Math.Abs(time.Seconds);

            if ((int)time.TotalHours > 0)
                return $"{totalHours:D2}:{minutes:D2}:{seconds:D2}";

            return $"{minutes:D2}:{seconds:D2}";

            //int totalHours = (int)time.TotalHours;

            //if (totalHours > 0)
            //    return $"{totalHours:D2}:{time.Minutes:D2}:{time.Seconds:D2}";

            //return $"{time.Minutes:D2}:{time.Seconds:D2}";


            //if (time.Hours > 0)
            //    return string.Format(TEXT_LONG_TIMESPAN_FORMAT, time);

            //return string.Format(TEXT_TIMESPAN_FORMAT, time);
        }
        public static void RefillLives()
        {
            Lives = MaxLivesCount;
            UpdateNewLife();
        }
        public static TimeSpan GetUnlimitedLivesRemainingTime()
        {
            TimeSpan remaining = Status.InfiniteModeDate - DateTime.Now;
            return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
        }

        public static void SaveLivesData()
        {
            if (Status == null) return;

            LivesSave data = new LivesSave
            {
                LivesCount = Status.LivesCount,
                InfiniteLives = Status.InfiniteMode,
                InfiniteLivesDateBinary = Status.InfiniteModeDate.ToBinary(),
            };

            // Set this based on the timer state
            if (Status.NewLifeTimerEnabled)
            {
                data.NewLifeDateBinary = Status.NewLifeDate.ToBinary();
            }
            else
            {
                data.NewLifeDateBinary = (DateTime.Now + LivesSystem.OneLifeSpan).ToBinary();
            }

            string json = JsonUtility.ToJson(data);
            PlayerPrefs.SetString("LivesData", json);
            PlayerPrefs.Save();
        }

        public static void StopAllAnimation()
        {
            if (CoroutineRunner.Instance == null)
                return; // Prevent accidental recreation

            if (infiniteModeCoroutine != null)
            {
                CoroutineRunner.Instance.StopCoroutine(infiniteModeCoroutine);
                infiniteModeCoroutine = null;
            }
                
            if (newLifeCoroutine != null)
            {
                CoroutineRunner.Instance.StopCoroutine(newLifeCoroutine);
                newLifeCoroutine = null;
            }
        }

        public delegate void StatusChangedDelegate(LivesStatus status);
    }
}

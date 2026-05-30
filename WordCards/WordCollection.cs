using System.Collections.ObjectModel; // 必須要有這行才能繼承 Collection

namespace WordCards
{
    public class WordCollection : Collection<WordItem>
    {
        /// <summary>
        /// 從字串陣列載入資料
        /// </summary>
        public void LoadFromStringArray(string[] lines)
        {
            this.Clear(); // 清空現有的資料

            // 將字串陣列的資料載入到 WordCollection 物件中
            foreach (string line in lines)
            {
                // 產生 WordItem 物件
                WordItem item = new WordItem(line);
                this.Add(item);
            }
        }
    }
}
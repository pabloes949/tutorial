

//wszystkie kolekcje dziedziczą o IEnumerable
//IEnumerable pozwala na przechodzenie po kolekcji za pomocą foreach

//IEnumerable >> ICollection
//ICollection nadaje kolekcjom metody: add, remove, itd.

//IEnumerable >> ICollection >> IList

List<string> imiona = new List<string>();
imiona.Add("Julia");
imiona.Add("Malwina");
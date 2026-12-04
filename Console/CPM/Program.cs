using CPM;

ActivitiesTable table = new();

table.AddActivity("A", 3);
table.AddActivity("B", 2, ["A"]);
table.AddActivity("C", 4, ["A"]);
table.AddActivity("D", 2, ["B", "C"]);

table.DisplayAll();

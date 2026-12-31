codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date)
    var
        MyInteger: Integer;
    begin
        MyInteger := [|Date2DMY(
            MyDate, // Day
            1
        )|];
        MyInteger := [|Date2DMY(
            MyDate, /// Day
            1
        )|];
        MyInteger := [|Date2DMY(
            MyDate, /* Day */
            1
        )|];
        MyInteger := [|Date2DMY(
            MyDate, /** Day */
            1
        )|];
    end;
}

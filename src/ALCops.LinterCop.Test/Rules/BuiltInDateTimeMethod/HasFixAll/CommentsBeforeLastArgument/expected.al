codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date)
    var
        MyInteger: Integer;
    begin
        MyInteger := MyDate.Day() // Day
        ;
        MyInteger := MyDate.Day() /// Day
        ;
        MyInteger := MyDate.Day() /* Day */;
        MyInteger := MyDate.Day() /** Day */;
    end;
}

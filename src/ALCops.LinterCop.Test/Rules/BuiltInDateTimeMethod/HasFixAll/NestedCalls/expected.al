codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date; MyCondition: Boolean)
    var
        MyInteger: Integer;
    begin
        MyInteger := CreateDateTime(MyDate, 0T).Date().Day();
    end;
}

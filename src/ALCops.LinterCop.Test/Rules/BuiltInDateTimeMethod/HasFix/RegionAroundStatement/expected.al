codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date; MyCondition: Boolean)
    var
        MyInteger: Integer;
    begin
#region MyRegion
        MyInteger := MyDate.Day();
#endregion
    end;
}

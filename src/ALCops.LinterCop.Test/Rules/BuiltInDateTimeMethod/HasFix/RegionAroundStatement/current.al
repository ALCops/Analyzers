codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date; MyCondition: Boolean)
    var
        MyInteger: Integer;
    begin
#region MyRegion
        MyInteger := [|Date2DMY(MyDate, 1)|];
#endregion
    end;
}

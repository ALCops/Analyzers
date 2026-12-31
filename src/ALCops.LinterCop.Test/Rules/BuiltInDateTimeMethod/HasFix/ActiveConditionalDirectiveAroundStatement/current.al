codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date; MyCondition: Boolean)
    var
        MyInteger: Integer;
    begin
#if not CLEAN25
        MyInteger := [|Date2DMY(MyDate, 1)|];
#endif
    end;
}

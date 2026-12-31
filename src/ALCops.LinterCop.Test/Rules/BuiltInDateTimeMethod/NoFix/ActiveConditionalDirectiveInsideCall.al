codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date; MyCondition: Boolean)
    var
        MyInteger: Integer;
    begin
        MyInteger := [|Date2DMY(
#if not CLEAN25
            MyDate,
#else
            Today(),
#endif
            1)|];
    end;
}

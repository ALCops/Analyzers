codeunit 50100 MyCodeunit
{
    var
        MyGlobalStyle: Text;

    procedure MyProcedure()
    var
        MyStyle: Text;
        MyStyles: array[2] of Text;
    begin
        MyStyle += [|'Standard'|];
        MyStyles[1] += [|'Standard'|];
        MyGlobalStyle += [|'Standard'|];
        this.MyGlobalStyle += [|'Standard'|];
    end;
}

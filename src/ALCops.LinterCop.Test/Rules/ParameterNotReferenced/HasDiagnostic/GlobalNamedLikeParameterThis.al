codeunit 50100 MyCodeunit
{
    var
        Name: Text;

    procedure MyProcedure([|Name: Text|]): Text
    begin
        exit(this.Name);
    end;
}

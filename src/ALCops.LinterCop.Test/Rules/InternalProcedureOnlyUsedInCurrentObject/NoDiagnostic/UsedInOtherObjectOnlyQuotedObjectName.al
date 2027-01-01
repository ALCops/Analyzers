codeunit 50100 "My Codeunit"
{
    internal procedure [|"My Procedure"|]()
    begin
    end;
}

codeunit 50101 MyOtherCodeunit
{
    var
        MyCodeunit: Codeunit "My Codeunit";

    procedure Caller()
    begin
        MyCodeunit."My Procedure"();
    end;
}

codeunit 50100 MyCodeunit
{
    Subtype = Test;

    [Test]
    procedure MyProcedure()
    var
        MyReference: Record MyReference;
        MyTestPages: array[2] of TestPage MyPage;
    begin
        [|MyReference.SetLoadFields(Description)|];
        MyReference.FindFirst();
        MyTestPages[1].Filter.SetFilter(MyTestPages[GetIndex(MyReference)].Filter.Description, 'A');
    end;

    local procedure GetIndex(MyReference: Record MyReference): Integer
    begin
        exit(1);
    end;
}

page 50100 MyPage
{
    SourceTable = MyReference;

    layout
    {
        area(Content)
        {
            part(Lines; MyPart) { }
        }
    }
}

page 50101 MyPart
{
    PageType = ListPart;
    SourceTable = MyReference;
}

table 50100 MyReference
{
    fields
    {
        field(1; "Code"; Code[10]) { }
        field(2; Description; Text[100]) { }
        field(3; Amount; Decimal) { }
    }

    keys
    {
        key(PK; "Code") { }
    }
}
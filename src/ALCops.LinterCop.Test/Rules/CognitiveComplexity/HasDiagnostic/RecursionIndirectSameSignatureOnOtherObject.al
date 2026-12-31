codeunit 50100 MyCodeunit
{
    procedure [|MyProcedure|]() // Cognitive Complexity: 15 (threshold >=15)
    var
        Helper: Codeunit Helper;
        i: Integer;
    begin
        if true then                    // +1 (nesting = 0)
            if true then                // +2 (nesting = 1)
                if true then            // +3 (nesting = 2)
                    if true then        // +4 (nesting = 3)
                        i += 1;
        while true do                   // +1 (nesting = 0)
            if true then                // +2 (nesting = 1)
                i += 1;
        repeat                          // +1 (nesting = 0)
            i += 1;
        until true;
        Helper.Relay();                 // +1 recursion
    end;
}

codeunit 50101 Helper
{
    procedure Relay()
    var
        MyCodeunit: Codeunit MyCodeunit;
    begin
        MyCodeunit.MyProcedure();
    end;
}

// Declares a procedure with the signature of Helper.Relay that does not call back.
codeunit 50102 Unrelated
{
    procedure Relay()
    begin
        Message('Relay');
    end;
}

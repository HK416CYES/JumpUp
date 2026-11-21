local PlayerController = Class('PlayerController')

function PlayerController:ctor(cs) self.cs = cs end
function PlayerController:Awake() end
function PlayerController:Start()
    self.rb = self.cs:GetComponent(typeof(Unity.Rigidbody2D))
    self.cc = self.cs:GetComponent(typeof(Unity.CapsuleCollider2D))
    self.animator = self.cs:GetComponent(typeof(Unity.Animator))
    self.rb.interpolation = Unity.RigidbodyInterpolation2D.Interpolate
    self.attackTimer = Time.time
    self.doubleJumpCount = 0
    self.landCheck = true
end
function PlayerController:Update()
    self:AnimationUpdate(); self:JumpUpdate(); self:JumpEndColliderUpdate(); self:LandCheckUpdate()
end
function PlayerController:FixedUpdate()
    if self.isAttacking then return end
    local x = self.cs.transform.position.x
    local canLeft, canRight = x > -20, x < 20
    local horizontal = 0
    if Input.GetKey(KeyCode.A) and canLeft then horizontal = -1 elseif Input.GetKey(KeyCode.D) and canRight then horizontal = 1 end
    self.animator:SetBool('isRun', horizontal ~= 0)
    self.rb.velocity = Vector2(horizontal * self.cs.moveSpeed, self.rb.velocity.y)
end
function PlayerController:JumpUpdate()
    if not Input.GetKeyDown(KeyCode.Space) then return end
    if self.animator:GetBool('isJump') and (not self.cs.isDoubleJumpEnabled or self.doubleJumpCount >= 2) then return end
    self.rb.velocity = Vector2(self.rb.velocity.x, 0)
    self.rb:AddForce(Vector2(0, self.cs.jumpForce), Unity.ForceMode2D.Impulse)
    GameBridge.PlaySound(CS.AudioConfig.Jump)
    self.doubleJumpCount = self.doubleJumpCount + 1
    GameBridge.Trace('PlayerJump', 'jump force='..self.cs.jumpForce..' count='..self.doubleJumpCount..' y='..self.cs.transform.position.y)
end
function PlayerController:JumpEndColliderUpdate()
    if not self.animator:GetBool('isJump') then return end
    self.cc.isTrigger = self.rb.velocity.y > 0
    self.landCheck = not self.cc.isTrigger
end
function PlayerController:LandCheckUpdate()
    if not self.landCheck then return end
    self.animator:SetBool('isJump', not GameBridge.IsGroundAt(self.cs.landCheckPos1, self.cs.landCheckPos2))
end
function PlayerController:AnimationUpdate()
    if self.rb.velocity.x == 0 then return end
    self.cs.player.transform.localScale = Vector3(self.rb.velocity.x > 0 and 1 or -1, 1, 1)
end
function PlayerController:OnCollisionEnter2D(collision)
    if collision.gameObject:CompareTag('Ground') then self.doubleJumpCount = 0 end
end
function PlayerController:EndAttack() self.isAttacking = false end
function PlayerController:ExportState() return { jumps = self.doubleJumpCount, attacking = self.isAttacking } end
function PlayerController:AfterReload(state) self.doubleJumpCount = state.jumps or 0; self.isAttacking = state.attacking or false; self:Start() end
return PlayerController
